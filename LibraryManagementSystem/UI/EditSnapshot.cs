using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    // Compare against the form as loaded, so undoing edits also clears the prompt.
    internal sealed class EditSnapshot
    {
        private readonly Dictionary<Control, string> original = new Dictionary<Control, string>();

        internal bool HasChanges => original.Any(pair => pair.Key.Text != pair.Value);

        internal void CaptureFields(IEnumerable<Control> fields)
        {
            original.Clear();
            foreach (var field in fields) original[field] = field.Text;
        }

        internal void Capture(Control panel)
        {
            original.Clear();
            if (panel != null) RememberFields(panel);
        }

        internal static bool ConfirmLeave(Control owner) =>
            Dialogs.ConfirmationDialog.Ask(owner, "Discard changes",
                "Leave this page and discard unsaved changes?", "Discard changes");

        // Wait for WinForms to finish moving its current cell before restoring a cancelled selection.
        internal static void WatchSelection(DataGridView grid, Func<bool> dirty, Action load)
        {
            DataGridViewRow previous = null;
            bool pending = false;
            grid.CurrentCellChanged += delegate {
                if (pending || previous == grid.CurrentRow) return;
                if (previous?.DataGridView == grid && dirty() && grid.IsHandleCreated)
                {
                    pending = true;
                    grid.BeginInvoke(new Action(() => {
                        try
                        {
                            if (grid.IsDisposed || previous == grid.CurrentRow) return;
                            if (previous.DataGridView == grid && !ConfirmLeave(grid))
                            {
                                grid.CurrentCell = previous.Cells[0];
                                return;
                            }
                            previous = grid.CurrentRow;
                            load();
                        }
                        finally { pending = false; }
                    }));
                    return;
                }
                previous = grid.CurrentRow;
                load();
            };
        }

        private void RememberFields(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is TextBoxBase || child is ComboBox) original[child] = child.Text;
                else if (!(child is DataGridView)) RememberFields(child);
            }
        }
    }
}
