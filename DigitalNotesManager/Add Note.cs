using DigitalNotesManager.Data;
using DigitalNotesManager.Models;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DigitalNotesManager
{
    public partial class NoteEditor : Form
    {
        private NotesDbContext db = new NotesDbContext();
        private int _userId;
        private Note? _note;
        public NoteEditor(int userId, int? noteId = null)
        {

            InitializeComponent();
            _userId = userId;
            cmbCategory.Items.AddRange(new string[] { "Personal", "Work", "Ideas", "Study", "Sports", "Other" });
            LoadNote(noteId);
        }


        private void LoadNote(int? noteId)
        {
            //if (noteId == null)
            //    return;
            _note = db.Notes.Find(noteId);
            if (_note == null) return;

            txtTitle.Text = _note.Title;
            rtb.Text = _note.Content;
            cmbCategory.Text = _note.Category;
            if (_note.ReminderDate.HasValue)
                dateTimePicker1.Value = _note.ReminderDate.Value;
        }

        //public void SaveToFile(string path)
        //{
        //    txtTitle.Text = path.GetType().Name;
        //    foreach (var item in )
        //    {

        //    }
        //}

        public void LoadFromFile(string path)
        {
            txtTitle.Text = Path.GetFileNameWithoutExtension(path);
            rtb.Text = File.ReadAllText(path);
        }

        //public void SaveToFile(string path)
        //{
        //    rtb.SaveFile(path, RichTextBoxStreamType.PlainText);
        //}

        public void Cut()
        {
            rtb.Cut();
        }
        public void Copy()
        {
            rtb.Copy();
        }
        public void Paste()
        {
            rtb.Paste();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_note == null)
            {
                _note = new Note
                {
                    Title = txtTitle.Text,
                    Content = rtb.Text,
                    Category = cmbCategory.Text,
                    CreationDate = DateTime.Now,
                    ReminderDate = dateTimePicker1.Value,
                    UserId = _userId
                };
                db.Notes.Add(_note);
            }
            else
            {
                var oldnote = db.Notes.Find(_note.NoteId);
                if (oldnote == null)
                    return;
                oldnote.Title = txtTitle.Text;
                oldnote.Content = rtb.Text;
                oldnote.Category = cmbCategory.Text;
                oldnote.ReminderDate = dateTimePicker1.Value;
            }
            db.SaveChanges();
            MessageBox.Show("Saved !");
            Close();
        }

        private void ToggleFontStyle(FontStyle style)
        {
            var richText = rtb;

            if (richText.SelectionFont == null) return;

            var current = rtb.SelectionFont.Style;
            var has = (current & style) == style;
            richText.SelectionFont = new System.Drawing.Font(richText.SelectionFont, has ? current & ~style : current | style);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void NoteEditor_Load(object sender, EventArgs e)
        {

        }
    }
}
