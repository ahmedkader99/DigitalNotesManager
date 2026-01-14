using DigitalNotesManager.Data;
using DigitalNotesManager.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Windows.Forms;

namespace DigitalNotesManager
{
    public partial class Main : Form
    {
        private NotesDbContext db = new NotesDbContext();
        private int _userId;
        private List<String[]> notes_save = new List<string[]>();


        private NotifyIcon notifyIcon;
        private System.Windows.Forms.Timer reminderTimer;


        public Main(int UserId)
        {
            _userId = UserId;

            InitializeComponent();
            //dataGridView1.Columns.Add("NoteId", "Note ID");
            //dataGridView1.Columns.Add("Title", "Title");
            //dataGridView1.Columns.Add("Category", "Category");
            //dataGridView1.Columns.Add("CreationDate", "Creation Date");
            //dataGridView1.Columns.Add("ReminderDate", "Reminder Date");

            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Clear();

            listView1.Columns.Add("Note ID", 80);
            listView1.Columns.Add("Title", 150);
            listView1.Columns.Add("Category", 100);
            listView1.Columns.Add("Creation Date", 120);
            listView1.Columns.Add("Reminder Date", 120);


            LoadNotesToGride();
            LoadCategories();
        }



        private void SetupNotifyIcon()
        {
            notifyIcon = new NotifyIcon();
            notifyIcon.Visible = true;
            notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            notifyIcon.BalloonTipTitle = "Note Reminder";
        }

        private void StartReminderTimer()
        {
            reminderTimer = new System.Windows.Forms.Timer();
            reminderTimer.Interval = 60_000; // check every minute
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        private void ReminderTimer_Tick(object sender, EventArgs e)
        {
           
            var now = DateTime.Now;
            var due = db.Notes.Where(n => n.UserId == _userId && n.ReminderDate.HasValue && n.ReminderDate.Value <= now).ToList();
            foreach (var n in due)
            {
                notifyIcon.BalloonTipText = $"Reminder: {n.Title} (at {n.ReminderDate})";
                notifyIcon.ShowBalloonTip(5000);
                // clear reminder so it won't repeat
                n.ReminderDate = null;
            }
            if (due.Count > 0) db.SaveChanges();
        }


















        private void LoadCategories()
        {
            var cats = db.Notes.Where(n => n.UserId == _userId && n.Category != null)
                .Select(n => n.Category).Distinct().ToList();
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All");
            comboBox1.Items.AddRange(cats.ToArray());
            comboBox1.SelectedIndex = 0;
        }

       
        private void LoadNotesToGride(string search = null, string category = null)
        {
            
            var obj = db.Notes.Where(n => n.UserId == _userId).ToList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                obj = obj.Where(n => n.Title.Contains(search) || n.Content.Contains(search)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
                obj = obj.Where(n => n.Category == category).ToList();

            var notes = obj.Select(n => new { n.NoteId, n.Title, n.Category, n.CreationDate, n.ReminderDate }).ToList();
            dataGridView1.DataSource = notes;

            foreach (var item in obj)
            {
                notes_save.Add(new string[] {item.Title,item.Category,item.Content,item.CreationDate.ToString()
                    ,item.ReminderDate.ToString()});
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NoteEditor noteEditor = new NoteEditor(_userId);
            //noteEditor.MdiParent = this;
            noteEditor.ShowDialog();
        }

        private void notesListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NotesList notesList = new NotesList(_userId);
            notesList.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About about = new About();

            about.Show();
        }


        private void saveExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (this.ActiveMdiChild is NoteEditor note)
            //{
                SaveFileDialog sfd = new SaveFileDialog() { Filter = "Text Files|*.txt|All Files|*.*" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string FilePath = sfd.FileName;
                    //string Extention = System.IO.Path.GetExtension(sfd.FileName);
                    SaveToFile(FilePath);
                }
            //}
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter SW = new StreamWriter(path))
            {
                foreach (var item in notes_save)
                {
                    SW.WriteLine($"Tiltle = {item[0]},\n Category = {item[1]},\n Content = {item[2]},\n Creatindate = {item[3]},\n Reminderdate = {item[4]}");
                }
                
            }
            MessageBox.Show("File Saved Suceecfully .. ");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog() { Filter = "Text Files|*.txt|All Files|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                var noteForm = new NoteEditor(_userId);
                //noteForm.MdiParent = this;
                noteForm.LoadFromFile(ofd.FileName);
                noteForm.Show();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var id = (int)dataGridView1.Rows[e.RowIndex].Cells[0].Value;
            var editform = new NoteEditor(_userId, id);
            //editform.MdiParent = this;
            editform.Show();
            LoadNotesToGride();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            notes_save.Clear();
            //dataGridView1.DataSource = null;
            //LoadNotesToGride(txtSearch.Text?.Trim(), comboBox1.SelectedItem?.ToString());

            listView1.Items.Clear();

            var note = db.Notes.Where(n => n.Title == txtSearch.Text || n.Category == comboBox1.SelectedItem).ToList();
            foreach (var n in note)
            {
                var item = new ListViewItem(n.NoteId.ToString()); // First column
                item.SubItems.Add(n.Title);
                item.SubItems.Add(n.Category);
                item.SubItems.Add(n.CreationDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(n.ReminderDate?.ToString("yyyy-MM-dd") ?? "—"); // handle null

                listView1.Items.Add(item);
            }


            notes_save.Clear();
            //to diplay filtered to datagridview
            //var notes = note.Select(n => new { n.NoteId, n.Title, n.Category, n.CreationDate, n.ReminderDate }).ToList();
            //dataGridView1.DataSource = notes;
            

            foreach (var item in note)
            {
                notes_save.Add(new string[] { item.Title, item.Category, item.Content, item.CreationDate.ToString(), item.ReminderDate.ToString() });
            }
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild is NoteEditor n)
                n.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild is NoteEditor n)
                n.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild is NoteEditor n)
                n.Paste();
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            var id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
            var editorNote = new NoteEditor(_userId,id);
            //editorNote.MdiParent = this;
            editorNote.Show();

        }
    }
}
