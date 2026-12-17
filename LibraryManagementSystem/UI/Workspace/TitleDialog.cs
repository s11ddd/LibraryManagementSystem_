using System;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Catalog
    {
        private static ComboBox CategoryPicker(string current)
        {
            var categories=new[]{"Fiction","Non-fiction","Poetry","Reference"};
            var picker=Options(categories);
            // An imported category belongs only to its existing title.
            if (!string.IsNullOrWhiteSpace(current))
            {
                int index=picker.FindStringExact(current);
                picker.SelectedIndex=index>=0 ? index : picker.Items.Add(current);
            }
            return picker;
        }

        // Keep the same draft and service validation as the detailed catalog editor.
        private void TitleDialog(bool adding)
        {
            var title=Input(draft.Title);
            var author=Input(draft.Author);
            var category=CategoryPicker(draft.Category);
            var resource=Options(new[]{"Book","E-book","Journal","Magazine"},draft.ResourceType??"Book",true);
            var isbn=Input(draft.ISBN);
            var call=Input(draft.CallNumber);
            var publisher=Input(draft.Publisher);
            var year=Input(draft.PublicationYear);
            bool advanced=false;
            Popup dialog=null;
            void CopyFields()
            {
                draft.Title=title.Text.Trim();
                draft.Author=author.Text.Trim();
                draft.Category=category.Text.Trim();
                draft.ResourceType=resource.Text.Trim();
                draft.ISBN=isbn.Text.Trim();
                draft.CallNumber=call.Text.Trim();
                draft.Publisher=publisher.Text.Trim();
                draft.PublicationYear=year.Text.Trim();
            }
            void Save()
            {
                CopyFields();
                Services.CatalogService.ValidateTitle(draft);
                if(!Ask(dialog,adding?"Add this title?":"Save changes?",Byline(draft),adding?"Add title":"Save changes"))return;
                Services.App.Catalog.SaveTitles(new[]{draft});
                dialog.DialogResult=DialogResult.OK;
            }
            using(dialog=new Popup(adding?"New title":"Edit title",810,508,Btn(adding?"Add title":"Save changes",Save,true)))
            {
                var b=dialog.Body;
                b.Fields(Field("Title",title),Field("Author",author));
                b.Fields(Field("Category",category),Field("Resource type",resource));
                b.Fields(Field("ISBN",isbn),Field("Call number",call));
                b.Fields(Field("Publisher",publisher),Field("Publication year",year));
                if(!adding)b.Add(Buttons(Btn("Manage copies and details",()=>{
                    CopyFields();
                    advanced=true;
                    dialog.Close();
                })),38);
                dialog.ShowOver(this);
                if(dialog.DialogResult==DialogResult.OK){Reload();return;}
            }
            if(!advanced){draft=null;return;}
            editor.TitleField.Text=draft.Title;
            editor.AuthorField.Text=draft.Author;
            editor.CategoryField.Text=draft.Category;
            editor.ResourceTypeField.Text=draft.ResourceType;
            editor.ISBNField.Text=draft.ISBN;
            editor.CallNumberField.Text=draft.CallNumber;
            editor.PublisherField.Text=draft.Publisher;
            editor.PublicationYearField.Text=draft.PublicationYear;
            ShowPanel(editor,"Edit catalog title");
        }
    }
}
