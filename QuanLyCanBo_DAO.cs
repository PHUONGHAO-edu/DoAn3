using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public class QuanLyCanBo_DAO
    {
        static SqlConnection con;
        public static List<QuanLyCanBo_DTO> LayCanBo()
        {
            string truyvan = "SELECT * FROM Nhan_vien";
            con = DataProvider.LayKetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<QuanLyCanBo> lstnhanvien = new List<QuanLyCanBo>();
            for(int i = 0; i < tb.Rows.Count; i++)
            {
                QuanLyCanBo_DTO nv = new QuanLyCanBo();
                nv.Ma_nhan_vien1 = tb.Rows[i]["Ma_nhan_vien"].ToString();
                nv.Ma_chuc_vu1 = tb.Rows[i]["Ma_chuc_vu"].ToString();
                nv.Ho_ten1 = tb.Rows[i]["Ho_tenNv"].ToString();
                nv.So_dien_thoai1 = tb.Rows[i]["So_dien_thoai"].ToString();
                nv.Gioi_tinh1 = tb.Rows[i]["Gioi_tinh"].ToString();
                nv.Dia_chi1 = tb.Rows[i]["Dia_chi"].ToString();
                nv.Ngay_sinh1 = tb.Rows[i]["Ngay_sinh"].ToString();
                nv.Luong1 = float.Parse(tb.Rows[i]["Luong"].ToString());
                lstnhanvien.Add(nv);
            }
            return lstnhanvien;
        }
        public static bool ThemNhanVien(QuanLyCanBo nv)
        {
            string truyvan = string.Format(@"INSERT INTO Nhan_vien (Ma_nhan_vien, Ma_chuc_vu, Ho_ten, So_dien_thoai, Gioi_tinh, Dia_chi, Ngay_sinh, Luong)  VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}')", nv.Ma_nhan_vien1, nv.Ma_chuc_vu1, nv.Ho_ten1, nv.So_dien_thoai1, nv.Gioi_tinh1, nv.Dia_chi1, nv.Ngay_sinh1, nv.Luong1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static bool XoaNhanVien(QuanLyCanBo nv)
        {
            string truyvan = string.Format(@"Delete from Nhan_vien where Ma_nhan_vien=N'{0}'", nv.Ma_nhan_vien1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;

        }
        public static bool SuaNhanVien(QuanLyCanBo nv)
        {
            string truyvan = string.Format(@"update Nhan_vien set Ma_chuc_vu=N'{0}',Ho_ten= N'{1}',So_dien_thoai= N'{2}',Gioi_tinh= N'{3}',Dia_chi= N'{4}',Ngay_sinh= N'{5}',Luong= N'{6}' where Ma_nhan_vien=N'{7}' ", nv.Ma_chuc_vu1, nv.Ho_ten1, nv.So_dien_thoai1, nv.Gioi_tinh1, nv.Dia_chi1, nv.Ngay_sinh1, nv.Luong1, nv.Ma_nhan_vien1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

    }
}
