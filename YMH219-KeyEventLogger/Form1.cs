using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly List<KeyEventRecord> _records = new List<KeyEventRecord>();

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            AddRecord(new KeyEventRecord("KeyDown", e.KeyCode.ToString(), e.KeyValue, string.Empty));
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            string displayChar = char.IsControl(e.KeyChar) ? "[Ctrl]" : e.KeyChar.ToString();
            AddRecord(new KeyEventRecord("KeyPress", "-", (int)e.KeyChar, displayChar));
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            AddRecord(new KeyEventRecord("KeyUp", e.KeyCode.ToString(), e.KeyValue, string.Empty));
        }

        private void AddRecord(KeyEventRecord record)
        {
            _records.Add(record);
            lstEvents.Items.Add(record.ToString());
            lstEvents.TopIndex = lstEvents.Items.Count - 1;
            UpdateStatus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _records.Clear();
            lstEvents.Items.Clear();
            UpdateStatus();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_records.Count == 0)
            {
                MessageBox.Show("Kaydedilecek klavye olayý bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyasý (*.txt)|*.txt";
                dialog.FileName = $"key-events-{DateTime.Now:yyyyMMdd-HHmmss}.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var item in _records)
                    {
                        sb.AppendLine(item.ToString());
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Kayýtlar baþarýyla dýþa aktarýldý.", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void UpdateStatus()
        {
            lblStatus.Text = $"Toplam Olay: {_records.Count}";
        }
    }
}