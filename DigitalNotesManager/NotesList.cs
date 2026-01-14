using DigitalNotesManager.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DigitalNotesManager
{

    public partial class NotesList : Form
    {
        private int _userId;
        private NotesDbContext db = new NotesDbContext();
        public NotesList(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadNotes(txtSearch.Text);
        }

        private void LoadNotes(string? filter = null)
        {
            var obj = db.Notes.Where(n => n.UserId == _userId);

            if (!string.IsNullOrWhiteSpace(filter))
                obj = obj.Where(n => n.Title.Contains(filter) || n.Content.Contains(filter));

            dataGridView1.DataSource = obj.Select(n => new
            {

                n.NoteId,
                n.Title,
                n.Category,
                n.CreationDate,
                n.ReminderDate
            }).ToList();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = (int)dataGridView1.Rows[e.RowIndex].Cells[0].Value;
            var editor = new NoteEditor(_userId,id);
            editor.Show();
        }
    }
}
