using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Fines
    {
        private readonly Sheet finesPanel = new Sheet(), summary = new Sheet();
        private readonly TextBox school = Input(), received = Input();
        private readonly ListBox matches = new ListBox {
            DisplayMember = nameof(MemberDetails.DisplayName), Font = Face(14), ForeColor = Ink,
            DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 36, IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle, Visible = false,
            TabStop = false, AccessibleName = "Matching members"
        };
        private readonly Label memberName = Caption("", 18, true), summaryTitle = Caption("", 18, true);
        private readonly Label total = Caption("", 14, true), change = Caption("", 14, true);
        private readonly Panel statusBar = new Panel();
        private readonly DataGridView items = Grid("Book title", "Due date", "Days overdue", "Daily fine", "Total fine");
        private Button secondary, primary;
        private List<MemberDetails> members = new List<MemberDetails>();
        private ILookup<string, FineCharge> unpaid = IndexCharges(null);
        private FineCharge[] current = new FineCharge[0];
        private string receipt;
        private decimal Due => current.Sum(c => c.Balance);
        private string Card => school.Text.Trim();
        private string Identity => memberName.Text + "  ·  " + Card;
        internal bool HasChanges => receipt == null && received.TextLength > 0;

        private static Control Pair(string label, Label value)
        {
            value.TextAlign = ContentAlignment.MiddleRight;
            var key = Caption(label);
            key.ForeColor = Color.FromArgb(121, 87, 92);
            return Line(key, value);
        }

        private void InitializePayments()
        {
            SuspendLayout();
            workspace.Hide();
            bell.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Notices.Attach(bell);
            secondary = Btn("Adjust fine", Adjust);
            primary = Btn("Record payment", () => { if (receipt == null) Collect(); else OpenLookup(); }, true);
            Controls.AddRange(new Control[] { matches, secondary, finesPanel, summary });
            foreach (var card in new[] { finesPanel, summary })
            {
                card.Padding = new Padding(24, 20, 24, 16);
                RoundedCorners.Apply(card, 13);
            }
            secondary.MinimumSize = new Size(110, 40);
            primary.MinimumSize = new Size(140, 40);
            finesPanel.Add(Caption("Outstanding fines", 18, true), 34);
            finesPanel.Add(Field("Search by name or school ID", school, 6), 70);
            finesPanel.Add(memberName, 44);
            finesPanel.Add(items);
            items.Columns[0].FillWeight = 155;
            items.Columns[1].FillWeight = 135;
            items.Columns[2].FillWeight = 110;
            items.Columns[1].MinimumWidth = 74;
            items.Columns[2].MinimumWidth = 68;
            items.Columns[3].MinimumWidth = items.Columns[4].MinimumWidth = 62;
            items.SizeChanged += (s,e) => {
                int inset = items.Width < 440 ? 1 : 5;
                items.DefaultCellStyle.Padding = new Padding(inset, 10, inset, 10);
                items.ColumnHeadersDefaultCellStyle.Padding = new Padding(inset, 8, inset, 8);
            };
            items.DefaultCellStyle.SelectionBackColor = Cream;
            items.RowTemplate.MinimumHeight = 54;
            items.TabStop = false;
            summary.Add(summaryTitle, 34);
            summary.Add(Pair("Total due", total), 48);
            summary.Add(new Panel { BackColor = Color.FromArgb(235, 211, 201) }, 1);
            summary.Add(Field("Amount received", received, 6), 72);
            summary.Add(Pair("Payment method", Caption("Cash", 14, true)), 34);
            summary.Add(Pair("Change", change), 44);
            summary.Add(new Panel()).MinimumSize = Size.Empty;
            summary.Add(statusBar, 56);
            statusBar.Dock = DockStyle.Fill;
            statusBar.Padding = new Padding(12, 0, 12, 0);
            statusBar.Font = Face(13, true);
            statusBar.Paint += (s,e) => TextRenderer.DrawText(e.Graphics, statusBar.AccessibleName,
                statusBar.Font, statusBar.DisplayRectangle, statusBar.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            RoundedCorners.Apply(statusBar, 6);
            statusBar.SizeChanged += (s,e) => UpdateStatusText();
            summary.Add(primary, 40);
            InitializeMatches();
            school.TextChanged += (s,e) => LookupMember();
            received.MaxLength = 16;
            received.Leave += (s,e) => {
                if (ValidPayment(out decimal amount)) received.Text = "₱" + amount.ToString("F2");
            };
            received.Enter += (s,e) => received.SelectAll();
            received.TextChanged += (s,e) => UpdateSummary();
            AutoScroll = true;
            SizeChanged += (s,e) => ArrangePayments();
            UpdateSummary();
            ResumeLayout();
        }

        private void ArrangePayments()
        {
            if (IsDisposed || ClientSize.Width < 100 || primary == null) return;
            AutoScrollPosition = Point.Empty;
            int margin = ClientSize.Width < 800 ? 18 : 34;
            int width = Math.Max(680, ClientSize.Width - 2 * margin);
            bool tall = ClientSize.Height >= 795;
            heading.Location = new Point(margin - 2, tall ? 45 : 28);
            int headerRight = ClientSize.Width - margin;
            bell.Location = new Point(headerRight - 60, heading.Top + 6);
            int top = tall ? 124 : 96;
            secondary.Location = new Point(headerRight - secondary.Width, top);

            int y = top + 56;
            int height = Math.Max(474, Math.Min(600, ClientSize.Height - y - 28));
            int extra = (height - 474) / 6;
            summary.RowStyles[1].Height = 58 + extra;
            summary.RowStyles[2].Height = 11 + extra;
            summary.RowStyles[3].Height = 82 + extra;
            summary.RowStyles[4].Height = 44 + extra;
            summary.RowStyles[5].Height = 54 + extra;
            int right = Math.Max(292, (width - 18) * 42 / 100);
            finesPanel.SetBounds(margin, y, width - right - 18, height);
            summary.SetBounds(margin + width - right, y, right, height);
            if (matches.Visible) ShowMatches();
        }

        internal void OpenLookup()
        {
            members = App.Member.Members();
            school.Clear();
            SetCharges(App.Fine.Charges());
            school.Focus();
        }

        internal void OpenCharge(FineCharge charge)
        {
            OpenLookup();
            if (charge != null) school.Text = charge.MemberId;
        }

        private static ILookup<string, FineCharge> IndexCharges(IEnumerable<FineCharge> records) =>
            (records ?? Enumerable.Empty<FineCharge>()).Where(c => c.Balance > 0)
                .ToLookup(c => c.MemberId, StringComparer.OrdinalIgnoreCase);

        public void SetCharges(IEnumerable<FineCharge> records)
        {
            unpaid = IndexCharges(records);
            LookupMember();
        }

        private void LookupMember()
        {
            receipt = null;
            var eligible = members.Where(m => unpaid.Contains(m.MemberId));
            var person = eligible.FirstOrDefault(m => string.Equals(m.MemberId, Card, StringComparison.OrdinalIgnoreCase));
            matches.Hide();
            matches.BeginUpdate();
            matches.Items.Clear();
            if (person == null && Card.Length > 0)
                foreach (var m in eligible.Where(m => Surface.Matches(Card, m.FullName, m.MemberId)))
                    matches.Items.Add(m);
            matches.EndUpdate();
            memberName.Text = person?.FullName ?? (Card.Length == 0 ? "Find a member" :
                matches.Items.Count == 0 ? "No matches with unpaid fines" : "Select a member");
            current = unpaid[Card].ToArray();
            received.Clear();
            DisplayItems();
            ShowMatches();
        }

        private void InitializeMatches()
        {
            matches.BringToFront();
            matches.DrawItem += (s,e) => {
                if (e.Index < 0 || e.Index >= matches.Items.Count) return;
                var member = (MemberDetails)matches.Items[e.Index];
                using (var brush = new SolidBrush(e.Index == matches.SelectedIndex ? Sand : Color.White))
                    e.Graphics.FillRectangle(brush, e.Bounds);
                var area = Rectangle.Inflate(e.Bounds, -10, 0);
                var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                int idWidth = Math.Min(area.Width / 2, TextRenderer.MeasureText(member.MemberId, matches.Font).Width + 5);
                var id = new Rectangle(area.Right - idWidth, area.Top, idWidth, area.Height);
                area.Width -= idWidth + 8;
                TextRenderer.DrawText(e.Graphics, member.FullName, matches.Font, area, Ink, flags);
                TextRenderer.DrawText(e.Graphics, member.MemberId, matches.Font, id, Wine, flags | TextFormatFlags.Right);
            };
            matches.MouseMove += (s,e) => {
                int index = matches.IndexFromPoint(e.Location);
                if (index >= 0) matches.SelectedIndex = index;
            };
            school.GotFocus += (s,e) => ShowMatches();
            school.Click += (s,e) => ShowMatches();
            school.LostFocus += (s,e) => {
                if (matches.Visible) BeginInvoke(new Action(() => {
                    if (!matches.Focused && !school.Focused) matches.Hide();
                }));
            };
            matches.LostFocus += (s,e) => matches.Hide();
            matches.MouseClick += (s,e) => {
                if (e.Button == MouseButtons.Left) ChooseMember(matches.IndexFromPoint(e.Location));
            };
            school.KeyDown += (s,e) => {
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    ShowMatches();
                    if (!matches.Visible) return;
                    matches.SelectedIndex = Math.Max(0, Math.Min(matches.Items.Count - 1,
                        matches.SelectedIndex + (e.KeyCode == Keys.Down ? 1 : -1)));
                }
                else if (e.KeyCode == Keys.Enter && matches.Visible)
                    ChooseMember(matches.Items.Count == 1 ? 0 : matches.SelectedIndex);
                else if (e.KeyCode == Keys.Escape && matches.Visible) matches.Hide();
                else return;
                e.SuppressKeyPress = true;
            };
        }

        private void ShowMatches()
        {
            if (!school.Focused || school.ReadOnly || matches.Items.Count == 0) return;
            var field = school.Parent.Parent;
            matches.SetBounds(finesPanel.Left + field.Left, finesPanel.Top + field.Bottom,
                field.Width, Math.Min(5, matches.Items.Count) * matches.ItemHeight + 4);
            matches.Show();
        }

        private void ChooseMember(int index)
        {
            if (index < 0 || index >= matches.Items.Count) return;
            school.Text = ((MemberDetails)matches.Items[index]).MemberId;
            received.Focus();
        }

        private void DisplayItems()
        {
            items.Rows.Clear();
            foreach (var c in current)
            {
                string label = c.Description;
                const string suffix = " · Overdue";
                if (c.DaysOverdue.HasValue && label.EndsWith(suffix, StringComparison.Ordinal))
                    label = label.Substring(0, label.Length - suffix.Length);
                if (c.OriginalAmount > c.Balance)
                    label += Environment.NewLine + "Reduction: " + Money(c.OriginalAmount - c.Balance);
                if (!string.IsNullOrEmpty(c.AdjustmentReason)) label += Environment.NewLine + c.AdjustmentReason;
                string days = c.DaysOverdue.HasValue
                    ? c.DaysOverdue.Value + (c.DaysOverdue.Value == 1 ? " day" : " days") : "—";
                items.Rows.Add(label, c.DueDate?.ToString("dd MMM yyyy") ?? "—", days, c.DailyFine.HasValue ? Money(c.DailyFine.Value) : "—", Money(c.Balance));
            }
            items.ClearSelection();
            bool paid = receipt != null;
            school.ReadOnly = received.ReadOnly = paid;
            summaryTitle.Text = paid ? "Payment receipt" : "Payment summary";
            primary.Text = paid ? "Next member" : "Record payment";
            secondary.Visible = !paid && App.Auth.Current?.Role == "Librarian";
            secondary.Enabled = !paid && Due > 0;
            UpdateSummary();
            ArrangePayments();
            Invalidate();
        }

        private bool ValidPayment(out decimal cash)
        {
            return decimal.TryParse(received.Text.Trim().TrimStart('₱'), System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.CurrentCulture, out cash) && Due > 0 && cash >= Due &&
                decimal.Round(cash, 2) == cash;
        }

        private void UpdateSummary()
        {
            bool valid = ValidPayment(out decimal cash);
            total.Text = Money(Due);
            change.Text = valid ? Money(cash - Due) : "—";
            primary.Enabled = receipt != null || valid;
            primary.BackColor = primary.Enabled ? Wine : Color.FromArgb(232, 218, 211);
            statusBar.BackColor = valid ? Color.FromArgb(230, 241, 233) : Sand;
            statusBar.ForeColor = valid ? Green : Wine;
            UpdateStatusText();
        }

        private void UpdateStatusText()
        {
            if (receipt != null)
            {
                string message = "Payment recorded · " + receipt;
                statusBar.AccessibleName = TextRenderer.MeasureText(message, statusBar.Font).Width <= statusBar.DisplayRectangle.Width
                    ? message : "Payment recorded" + Environment.NewLine + receipt;
            }
            else statusBar.AccessibleName = ValidPayment(out _) ? "Balance after payment · " + Money(0) :
                current.Length == 0 && (Card.Length == 0 || matches.Items.Count > 0) ? "Select a member to view fines." :
                Due == 0 ? "No outstanding fines" :
                "Enter the full amount or more.";
            statusBar.Invalidate();
        }

        private Popup FineDialog(string title, int height, Button action, bool back = false)
        {
            var popup = new Popup(title, 544, height, action);
            popup.Header.Height = 50;
            popup.Header.Padding = new Padding(20, 14, 12, 0);
            popup.Body.Padding = new Padding(24, 0, 24, 0);
            popup.Body.Add(Caption(Identity), 26).ForeColor = Color.FromArgb(119, 84, 89);
            popup.Body.Add(new Panel { BackColor = Color.FromArgb(235, 211, 201) }, 1);
            var footer = popup.Controls.OfType<FlowLayoutPanel>().Single();
            footer.Height = 66;
            footer.Padding = new Padding(0, 1, 19, 0);
            foreach (Button button in footer.Controls)
            {
                button.MinimumSize = new Size(74, 40);
                button.Margin = new Padding(5, 0, 5, 0);
                if (back && button != action) button.Text = "Back";
            }
            return popup;
        }

        private bool Review(string title, string action, params string[] rows)
        {
            var confirm = Btn(action, () => { }, true);
            confirm.DialogResult = DialogResult.OK;
            bool adjustment = rows.Contains("Reason");
            using (var popup = FineDialog(title, adjustment ? 362 : 290, confirm, adjustment))
            {
                for (int i = 0; i < rows.Length; i += 2)
                {
                    var value = Caption(rows[i + 1], 14, true);
                    if (rows[i] == "Change")
                    {
                        var label = Caption("Change", 14, true);
                        value.TextAlign = ContentAlignment.MiddleRight;
                        label.ForeColor = value.ForeColor = Wine;
                        var band = popup.Body.Add(Line(label, value), 42);
                        band.Padding = new Padding(10, 0, 10, 0);
                        band.BackColor = Sand;
                        RoundedCorners.Apply(band, 7);
                    }
                    else popup.Body.Add(Pair(rows[i], value), rows[i] == "Reason" ? 72 : 24);
                }
                popup.ShowOver(this);
                return popup.DialogResult == DialogResult.OK;
            }
        }

        private void Collect()
        {
            if (!ValidPayment(out decimal cash) || !Review("Record payment?", "Confirm payment",
                "Applied to fines", Money(Due), "Cash received", Money(cash), "Change", Money(cash - Due))) return;
            receipt = App.Fine.Settle(current[0].MemberId, current, cash);
            received.Text = "₱" + cash.ToString("F2");
            DisplayItems();
        }

        private void Adjust()
        {
            if (Due <= 0 || App.Auth.Current?.Role != "Librarian") return;
            string value = "", reason = "";
            while (true)
            {
                var next = Btn("Review adjustment", () => { }, true);
                next.DialogResult = DialogResult.OK;
                decimal adjusted = 0;
                string delta;
                using (var popup = FineDialog("Adjust fine", 436, next))
                {
                    popup.Body.Add(new Panel(), 20);
                    popup.Body.Add(Pair("Total outstanding fine", Caption(Money(Due), 14, true)), 22);
                    var input = Input(value);
                    input.MaxLength = 9;
                    var why = Input(reason);
                    why.MaxLength = 60;
                    var amountBox = new Panel { BackColor = Color.White, Dock = DockStyle.Right, Width = 155 };
                    input.AccessibleName = "Adjusted total";
                    input.SetBounds(10, (44 - input.Height) / 2, 135, input.Height);
                    amountBox.Controls.Add(input);
                    var amountRow = popup.Body.Add(new Panel(), 44);
                    var label = Caption("Adjusted total · whole pesos");
                    label.ForeColor = Color.FromArgb(121, 87, 92);
                    label.Dock = DockStyle.Fill;
                    amountRow.Controls.Add(label);
                    amountRow.Controls.Add(amountBox);
                    RoundedCorners.ApplyInput(amountBox);
                    var difference = Caption("", 14, true);
                    popup.Body.Add(Pair("Adjustment", difference), 32);
                    var reasonField = Field("Reason · type letters and spaces", why, 4);
                    why.Parent.Height = 44;
                    popup.Body.Add(reasonField, 72);
                    void ValidateFields()
                    {
                        bool ok = decimal.TryParse(input.Text, System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.CurrentCulture, out adjusted);
                        difference.Text = !ok || adjusted == Due ? Money(0) :
                            (adjusted > Due ? "+" : "−") + Money(Math.Abs(adjusted - Due));
                        next.Enabled = ok && adjusted != Due && FineService.ValidReason(why.Text);
                    }
                    input.TextChanged += (s,e) => ValidateFields();
                    why.TextChanged += (s,e) => ValidateFields();
                    ValidateFields();
                    popup.ShowOver(this);
                    if (popup.DialogResult != DialogResult.OK) return;
                    value = input.Text;
                    reason = why.Text.Trim();
                    delta = difference.Text;
                }
                if (!Review("Confirm adjustment?", "Confirm adjustment", "Original total", Money(Due),
                    "Adjustment", delta, "Adjusted total", Money(adjusted), "Reason", reason)) continue;
                App.Fine.AdjustTotal(current[0].MemberId, current, adjusted, reason);
                unpaid = IndexCharges(App.Fine.Charges());
                current = unpaid[Card].ToArray();
                if (current.Length == 0)
                {
                    LookupMember();
                    return;
                }
                DisplayItems();
                return;
            }
        }
    }
}
