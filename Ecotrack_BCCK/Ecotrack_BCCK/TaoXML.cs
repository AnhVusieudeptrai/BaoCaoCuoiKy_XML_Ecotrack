using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Ecotrack_BCCK
{
    public class TaoXML
    {
        private string strCon = @"Data Source=localhost;Initial Catalog=dbECOTRACK;Integrated Security=True";
        // LocalWebServer để mở báo cáo
        private LocalWebServer server;
  
        // Tạo file XML từ DataGridView (có thể xuất toàn bộ hoặc chỉ dòng chọn)
        public void TaoXML_TuDGV(DataGridView dgv, string fileName)
        {
            DataTable dt = new DataTable("ThongKeList");
            // Thêm cột dựa trên tên cột của DataGridView
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                dt.Columns.Add(col.Name);
            }
            // Lấy các dòng cần xuất: nếu có chọn dòng thì chỉ xuất dòng chọn, ngược lại xuất tất cả
            var rowsToExport = dgv.SelectedRows.Count > 0
                               ? dgv.SelectedRows.Cast<DataGridViewRow>()
                               : dgv.Rows.Cast<DataGridViewRow>();
            foreach (DataGridViewRow row in rowsToExport)
            {
                if (!row.IsNewRow)
                {
                    DataRow dr = dt.NewRow();
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        dr[col.Name] = row.Cells[col.Name].Value?.ToString() ?? "";
                    }
                    dt.Rows.Add(dr);
                }
            }
            dt.WriteXml(Path.Combine(Application.StartupPath, fileName), XmlWriteMode.WriteSchema);
        }

        // Tạo file XML từ FlowLayoutPanel chứa các UC_LichSu
        public void TaoXML_TuFlow(FlowLayoutPanel flow, string fileName)
        {
            DataTable dt = new DataTable("Table");
            dt.Columns.Add("Ten");
            dt.Columns.Add("Ngay");
            dt.Columns.Add("Diem");
            foreach (Control c in flow.Controls)
            {
                dynamic item = c;
                try
                {
                    dt.Rows.Add(item.Ten, item.Ngay.ToString("yyyy-MM-dd HH:mm:ss"), item.Diem);
                }
                catch { }
            }
            dt.WriteXml(Path.Combine(Application.StartupPath, fileName), XmlWriteMode.WriteSchema);
        }

        // Mở báo cáo HTML trên localhost thông qua LocalWebServer
        public void MoBaoCao(string url, string reportFile)
        {
            string reportPath = Path.Combine(Application.StartupPath, reportFile);
            if (!File.Exists(reportPath))
            {
                MessageBox.Show($"Không tìm thấy file {reportFile}!", "Lỗi");
                return;
            }
            if (server == null)
            {
                server = new LocalWebServer(url, Application.StartupPath);
                server.Start();
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = url + reportFile,
                UseShellExecute = true
            });
        }

        // Đọc XML vào DataTable
        public DataTable LoadDataTable(string fileName)
        {
            DataTable dt = new DataTable();
            string filePath = Path.Combine(Application.StartupPath, fileName);
            if (File.Exists(filePath))
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    dt.ReadXml(fs);
                }
            }
            else
            {
                MessageBox.Show("File không tồn tại: " + filePath);
            }
            return dt;
        }

        //Thêm mới vào file XML
        public void Them(string FileXML, string xml)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(FileXML);
                XmlNode currNode = doc.DocumentElement;
                XmlDocumentFragment frag = doc.CreateDocumentFragment();
                frag.InnerXml = xml;
                currNode.InsertAfter(frag, currNode.LastChild);
                doc.Save(FileXML);
            }
            catch
            {
                MessageBox.Show("Lỗi khi thêm XML");
            }
        }

        // Xóa trong file XML 
        public void Xoa(string FileXML, string xPath)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(FileXML);
                XmlNode node = doc.SelectSingleNode(xPath);
                if (node != null)
                {
                    doc.DocumentElement.RemoveChild(node);
                    doc.Save(FileXML);
                }
            }
            catch
            {
                MessageBox.Show("Lỗi khi xóa XML");
            }
        }

        // Sửa trong XML 
        public void Sua(string FileXML, string xPath, string newXml, string newNodeName)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(FileXML);
            XmlNode oldNode = doc.SelectSingleNode(xPath);
            if (oldNode != null)
            {
                XmlElement newNode = doc.CreateElement(newNodeName);
                newNode.InnerXml = newXml;
                doc.DocumentElement.ReplaceChild(newNode, oldNode);
                doc.Save(FileXML);
            }
        }

        // Lấy giá trị của một cột dựa vào điều kiện cột khác
        public string LayGiaTri(string FileXML, string truongA, string giaTriA, string truongB)
        {
            DataTable dt = LoadDataTable(FileXML);
            foreach (DataRow row in dt.Rows)
            {
                if (row[truongA].ToString().Trim() == giaTriA)
                    return row[truongB].ToString();
            }
            return "";
        }

        // Kiểm tra tồn tại giá trị trong XML
        public bool KiemTra(string FileXML, string truong, string giaTri)
        {
            DataTable dt = LoadDataTable(FileXML);
            dt.DefaultView.RowFilter = $"{truong} = '{giaTri}'";
            return dt.DefaultView.Count > 0;
        }

        // Tìm kiếm XML và load dữ liệu vào DataGridView
        public void TimKiem(string FileXML, string xPath, DataGridView dgv)
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(Path.Combine(Application.StartupPath, FileXML));
            XmlNode node = xDoc.SelectSingleNode(xPath);
            if (node != null)
            {
                DataSet ds = new DataSet();
                using (XmlNodeReader nr = new XmlNodeReader(node))
                {
                    ds.ReadXml(nr);
                    dgv.DataSource = ds.Tables.Count > 0 ? ds.Tables[0] : null;
                }
            }
        }

        // Thực thi câu lệnh SQL không trả về dữ liệu
        public void ExecuteNonQuery(string sql)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Thêm dữ liệu cuối XML vào Database
        public void Them_Database(string tableName, string FileXML)
        {
            DataTable dt = LoadDataTable(FileXML);
            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[dt.Rows.Count - 1];
            string sql = $"INSERT INTO {tableName} VALUES(";
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sql += $"N'{row[i].ToString().Trim()}'";
                if (i < dt.Columns.Count - 1) sql += ",";
            }
            sql += ")";
            ExecuteNonQuery(sql);
        }

        //Cập nhật toàn bộ dữ liệu XML vào Database
        public void CapNhapTungBang(string tableName, string FileXML)
        {
            DataTable dt = LoadDataTable(FileXML);
            foreach (DataRow row in dt.Rows)
            {
                string sql = $"INSERT INTO {tableName} VALUES(";
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sql += $"N'{row[i].ToString().Trim()}'";
                    if (i < dt.Columns.Count - 1) sql += ",";
                }
                sql += ")";
                ExecuteNonQuery(sql);
            }
        }

        // Chuyển XML sang HTML bằng XSLT và mở file HTML
        public void TimKiemXSLT(string data, string xmlFile, string xsltFile)
        {
            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltFile + ".xslt");
            XsltArgumentList args = new XsltArgumentList();
            args.AddParam("Data", "", data);
            using (XmlWriter writer = XmlWriter.Create(xmlFile + ".html"))
            {
                xslt.Transform(new XPathDocument(xmlFile + ".xml"), args, writer);
            }
            System.Diagnostics.Process.Start(xmlFile + ".html");
        }
    }
}
