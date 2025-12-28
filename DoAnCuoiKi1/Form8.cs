using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form8_Load);

        }

        class HangKho
        {
            public string MaHang;
            public string TenHang;
            public decimal GiaGoc;
        }

        List<HangKho> KhoChung = new List<HangKho>()
{
    new HangKho(){ MaHang="MH001", TenHang="Coca", GiaGoc=10000 },
    new HangKho(){ MaHang="MH002", TenHang="Pepsi", GiaGoc=12000 },
    new HangKho(){ MaHang="MH003", TenHang="Sting", GiaGoc=15000 }
};


        private void Form8_Load(object sender, EventArgs e)
        {
            dataGridViewThanhtoan.AutoGenerateColumns = false;
            dataGridViewThanhtoan.Columns.Clear();

            dataGridViewThanhtoan.ColumnCount = 5;
            dataGridViewThanhtoan.Columns[0].Name = "Mã món hàng";
            dataGridViewThanhtoan.Columns[1].Name = "Tên món hàng";
            dataGridViewThanhtoan.Columns[2].Name = "Số lượng";
            dataGridViewThanhtoan.Columns[3].Name = "Giá gốc";
            dataGridViewThanhtoan.Columns[4].Name = "Tổng giá";

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text =
            DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnthemhangthanhtoan_Click(object sender, EventArgs e)
        {
            // kiểm tra số lượng
            if (!int.TryParse(txtsoluongthanhtoan.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng chỉ được nhập số!");
                return;
            }

            // truy vấn mã hàng trong kho chung
            HangKho hang = KhoChung.FirstOrDefault(
                x => x.MaHang == txtmonhangthanhtoan.Text
            );

            if (hang == null)
            {
                MessageBox.Show("Mã hàng không tồn tại! Vui lòng nhập lại!");
                return;
            }

            decimal tongGia = hang.GiaGoc * soLuong;

            dataGridViewThanhtoan.Rows.Add(
                hang.MaHang,
                hang.TenHang,
                soLuong,
                hang.GiaGoc,
                tongGia
            );

            CapNhatTongDon();
        }

        private void btnxoahangthanhtoan_Click(object sender, EventArgs e)
        {
            if (dataGridViewThanhtoan.CurrentRow == null) return;

                dataGridViewThanhtoan.Rows.RemoveAt(
                dataGridViewThanhtoan.CurrentRow.Index
            );

            CapNhatTongDon();
        }

        private void btnsuahangthanhtoan_Click(object sender, EventArgs e)
        {
            if (dataGridViewThanhtoan.CurrentRow == null) return;

            if (!int.TryParse(txtsoluongthanhtoan.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng chỉ được nhập số!");
                return;
            }

            int row = dataGridViewThanhtoan.CurrentRow.Index;
            decimal gia = Convert.ToDecimal(
                dataGridViewThanhtoan.Rows[row].Cells[3].Value
            );

            dataGridViewThanhtoan.Rows[row].Cells[2].Value = soLuong;
            dataGridViewThanhtoan.Rows[row].Cells[4].Value = gia * soLuong;

            CapNhatTongDon();
        }

        private void dataGridViewThanhtoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtmonhangthanhtoan.Text =
                dataGridViewThanhtoan.Rows[e.RowIndex].Cells[0].Value.ToString();

            txtsoluongthanhtoan.Text =
                dataGridViewThanhtoan.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        void CapNhatTongDon()
        {
            decimal tong = 0;
            foreach (DataGridViewRow r in dataGridViewThanhtoan.Rows)
            {
                tong += Convert.ToDecimal(r.Cells[4].Value);
            }
            txtTongGiathanhtoan.Text = tong.ToString("N0");
        }

        private void btnvetrangchinh_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void btnhoantatthanhtoan_Click(object sender, EventArgs e)
        {

            if (dataGridViewThanhtoan.Rows.Count <= 1)
            {
                MessageBox.Show("Chưa có mặt hàng nào để thanh toán!");
                return;
            }

            Form9 f = new Form9();
            f.TongTien = txtTongGiathanhtoan.Text;
            f.Show();
            this.Hide();
        }
    }
}
