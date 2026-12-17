using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    internal sealed class NameFields
    {
        private readonly TextBox first=Surface.Input(), middle=Surface.Input(), last=Surface.Input();
        private string original, initial;
        private readonly RequiredField firstField,lastField;

        internal NameFields(UserControl view)
        {
            foreach(Control child in view.Controls)
                if(child.Top>=70)child.Top+=75;
            var firstBox=Surface.Field("First name",first);
            var lastBox=Surface.Field("Last name",last);
            firstField=new RequiredField(first,firstBox.Controls.OfType<Label>().Single());
            lastField=new RequiredField(last,lastBox.Controls.OfType<Label>().Single());
            var fields=Surface.Line(firstBox,Surface.Field("Middle name (optional)",middle),lastBox);
            fields.SetBounds(0,75,view.Width,64);
            fields.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
            view.Controls.Add(fields);
            first.Name="firstName";
            last.Name="lastName";
        }
        private string Combined => string.Join(" ",new[]{first.Text,middle.Text,last.Text}
            .Select(s=>s.Trim()).Where(s=>s.Length>0));
        internal void Display(string name)
        {
            firstField.Reset();
            lastField.Reset();
            original=name;
            var parts=(name??"").Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            first.Text=parts.FirstOrDefault()??"";
            middle.Text=string.Join(" ",parts.Skip(1).Take(Math.Max(0,parts.Length-2)));
            last.Text=parts.Length>1?parts.Last():"";
            initial=Combined;
        }
        internal bool TryValue(out string value)
        {
            value=Combined;
            if(!string.IsNullOrWhiteSpace(original)&&initial==value){
                value=original;
                return true;
            }
            bool firstValid=firstField.Check();
            bool lastValid=lastField.Check();
            if(!firstValid)first.Focus();
            else if(!lastValid)last.Focus();
            return firstValid && lastValid;
        }
    }

    internal sealed class RequiredField
    {
        private readonly TextBox input;
        private readonly Label label;
        private readonly string caption;
        private readonly System.Drawing.Color color;

        internal RequiredField(TextBox input,Label label)
        {
            this.input=input;
            this.label=label;
            caption=label.Text;
            color=label.ForeColor;
            input.TextChanged+=(s,e)=>{if(!string.IsNullOrWhiteSpace(input.Text))Reset();};
        }

        internal void Reset()
        {
            label.Text=caption;
            label.ForeColor=color;
        }

        internal bool Check()
        {
            if(!string.IsNullOrWhiteSpace(input.Text))return true;
            label.Text=caption+" is required";
            label.ForeColor=Surface.Wine;
            return false;
        }
    }
}
