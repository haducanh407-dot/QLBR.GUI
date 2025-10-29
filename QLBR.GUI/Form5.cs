using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBR.GUI
{
    public partial class Form5 : Form
    {
        private int _nextId = 1;

        public Form5()
        {
            InitializeComponent();
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            ResetFields();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || comboBoxPosition.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ Tên và Chức vụ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Rows.Add(_nextId++, textBoxName.Text.Trim(), comboBoxPosition.SelectedItem.ToString());
            ResetFields();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hàng để sửa.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxName.Text) || comboBoxPosition.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ Tên và Chức vụ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridView1.CurrentRow;
            row.Cells[1].Value = textBoxName.Text.Trim();
            row.Cells[2].Value = comboBoxPosition.SelectedItem.ToString();
            ResetFields();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hàng để xóa.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa HLV này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                ResetFields();
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetFields()
        {
            textBoxName.Clear();
            comboBoxPosition.SelectedIndex = -1;
            textBoxSearch.Clear();
            dataGridView1.ClearSelection();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            textBoxName.Text = row.Cells[1].Value?.ToString();
            var pos = row.Cells[2].Value?.ToString();
            if (pos != null && comboBoxPosition.Items.Contains(pos))
            {
                comboBoxPosition.SelectedItem = pos;
            }
            else
            {
                comboBoxPosition.SelectedIndex = -1;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellClick(sender, e);
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            var key = textBoxSearch.Text.Trim().ToLower();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Visible = string.IsNullOrEmpty(key) ||
                              (row.Cells[1].Value != null && row.Cells[1].Value.ToString().ToLower().Contains(key)) ||
                              (row.Cells[2].Value != null && row.Cells[2].Value.ToString().ToLower().Contains(key));
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var idx = dataGridView1.CurrentRow.Index;
                dataGridView1.CurrentCell = dataGridView1[1, idx];
                dataGridView1.BeginEdit(true);
                dataGridView1_CellClick(this, new DataGridViewCellEventArgs(0, idx));
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            buttonDelete_Click(sender, e);
        }
    }
}
