using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    // Keep the Designer controls and their click handlers. Each process owns its
    // toolbar, even when its buttons are displayed above the shared card.
    internal sealed class WorkspaceLayout
    {
        private const int Inset = 24;
        private readonly UserControl page;
        private readonly Control[] cards;
        private readonly List<Control> tabs = new List<Control>();
        private readonly List<Control> actions = new List<Control>();
        private readonly Dictionary<Control, Control[]> rows = new Dictionary<Control, Control[]>();
        private readonly Dictionary<Control, Rectangle> original = new Dictionary<Control, Rectangle>();
        private bool updating = true;

        public static void Attach(UserControl page, params Control[] cards)
        {
            TableAppearance.ApplyToChildren(page);
            void Initialize(object sender, EventArgs e)
            {
                page.Load -= Initialize;
                if (page.Site?.DesignMode != true)
                    new WorkspaceLayout(page, cards);
            }
            page.Load += Initialize;
        }

        private WorkspaceLayout(UserControl page, Control[] cards)
        {
            this.page = page;
            this.cards = cards;
            page.AutoScroll = false;
            foreach (Control card in cards) Prepare(card);
            updating = false;
            page.SizeChanged += Arrange;
            page.VisibleChanged += Arrange;
            Arrange(page, EventArgs.Empty);
        }

        private void Prepare(Control container)
        {
            var body = new List<Control>();
            foreach (var child in container.Controls.Cast<Control>().OrderBy(c => c.Top).ToArray())
            {
                if (child is FlowLayoutPanel || child is Button)
                {
                    MoveActions(child);
                    continue;
                }
                if (child is TableLayoutPanel table && table.Name == "directoryLayout")
                {
                    MoveActions(table.GetControlFromPosition(0, 3));
                    table.RowStyles[2] = new RowStyle(SizeType.Percent, 100);
                    table.RowStyles[3] = new RowStyle(SizeType.Absolute, 0);
                }
                if (child is UserControl || child.Name == "content" || child.Name == "processPanel" ||
                    child.Name == "receiptPanel" || child.Name == "loanPanel")
                    Prepare(child);
                if (child is DataGridView grid) grid.ScrollBars = ScrollBars.Vertical;
                original[child] = child.Bounds;
                child.VisibleChanged += Arrange;
                body.Add(child);
            }
            rows[container] = body.ToArray();
        }

        private void MoveActions(Control group)
        {
            if (group == null) return;
            var owner = group.Parent;
            if (owner.Name == "directoryLayout") owner = owner.Parent;
            var host = new Panel { BackColor = Color.Transparent, Visible = owner.Visible };
            var target = group.Name == "tabs" || (page is Pages.Fines && group.Name == "actions")
                ? tabs : actions;
            target.Add(group);
            group.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            if (group is FlowLayoutPanel flow)
            {
                flow.WrapContents = false;
                flow.AutoSize = true;
                flow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                flow.BackColor = Color.Transparent;
                foreach (Control button in flow.Controls)
                {
                    button.VisibleChanged += Arrange;
                    button.TextChanged += Arrange;
                }
            }
            host.Controls.Add(group);
            group.Location = Point.Empty;
            page.Controls.Add(host);
            owner.VisibleChanged += delegate { host.Visible = owner.Visible; Arrange(owner, EventArgs.Empty); };
            group.VisibleChanged += Arrange;
            group.SizeChanged += Arrange;
        }

        private void Arrange(object sender, EventArgs e)
        {
            if (updating || !page.Visible || page.IsDisposed || page.Disposing) return;
            var card = cards.FirstOrDefault(c => c.Visible);
            if (card == null) return;
            updating = true;
            page.SuspendLayout();
            try
            {
                int left = card.Left;
                int right = card.Right;
                int top = 108;
                var modes = Measure(tabs);
                var commands = Measure(actions);
                foreach (var host in modes)
                {
                    host.Location = new Point(left, top);
                    left += host.Width + 9;
                }
                int width = commands.Sum(c => c.Width + 9) - 9;
                if (right - width < left && modes.Length > 0) top += 44;
                int x = right - width;
                foreach (var host in commands)
                {
                    host.Location = new Point(x, top);
                    x += host.Width + 9;
                }
                card.Top = top + 54;
                var visible = new List<Control>();
                CollectRows(card, visible);
                int height = 2 * Inset;
                Control previous = null;
                var flexible = new List<Control>();
                foreach (Control row in visible)
                {
                    height += Gap(previous, row) + original[row].Height;
                    // Single-copy summaries stay compact even on a maximized window.
                    if (row.Name == "directoryLayout" ||
                        (row is DataGridView && row.Name != "copiesGrid" &&
                         !(row.Parent is Pages.CirculationPanels.CheckoutView && row.Name == "copies")))
                        flexible.Add(row);
                    previous = row;
                }
                int extra = 0;
                if (flexible.Count > 0)
                {
                    int available = page.ClientSize.Height - card.Top - 34;
                    extra = Math.Max(0, available - height);
                }
                card.Height = height + extra;
                var offsets = new Dictionary<Control, int> { [card] = 0 };
                int y = Inset;
                previous = null;
                foreach (Control row in visible)
                {
                    y += Gap(previous, row);
                    int rowHeight = original[row].Height;
                    if (flexible.Contains(row)) rowHeight += extra / flexible.Count;
                    row.SetBounds(row.Left, y - ParentOffset(row.Parent, card, y, offsets), row.Width, rowHeight);
                    y += rowHeight;
                    previous = row;
                }
            }
            finally
            {
                page.ResumeLayout(true);
                updating = false;
            }
        }

        private static Control[] Measure(List<Control> groups)
        {
            var visible = new List<Control>();
            foreach (Control group in groups)
            {
                Control host = group.Parent;
                if (host == null || !host.Visible) continue;
                if (!group.Visible || (group is FlowLayoutPanel flow &&
                    !flow.Controls.Cast<Control>().Any(c => c.Visible)))
                {
                    host.Size = Size.Empty;
                    continue;
                }
                host.Size = group.AutoSize ? group.GetPreferredSize(Size.Empty) : group.Size;
                visible.Add(host);
            }
            return visible.ToArray();
        }

        private void CollectRows(Control parent, List<Control> result)
        {
            foreach (var child in rows[parent].Where(c => c.Visible))
            {
                if (rows.ContainsKey(child)) CollectRows(child, result);
                else result.Add(child);
            }
        }

        private int Gap(Control previous, Control current)
        {
            if (previous == null) return 0;
            if (previous.Parent != current.Parent) return 15;
            return Math.Max(3, Math.Min(16, original[current].Top - original[previous].Bottom));
        }

        // The nested process and receipt panels share the card's inner area.
        private static int ParentOffset(Control parent, Control card, int top, Dictionary<Control, int> offsets)
        {
            if (offsets.TryGetValue(parent, out int position)) return position;
            int offset = ParentOffset(parent.Parent, card, top, offsets);
            parent.Top = top - offset;
            parent.Height = card.Height - Inset - top;
            offsets[parent] = top;
            return top;
        }
    }
}
