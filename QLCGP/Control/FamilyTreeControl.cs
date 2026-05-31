using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLCGP.Data;

namespace QLCGP.Control
{
    public partial class FamilyTreeControl : UserControl
    {
        public FamilyTreeControl()
        {
            InitializeComponent();
            // Bật chế độ chống nhấp nháy màn hình khi cuộn hoặc phóng to
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.DoubleBuffer |
                          ControlStyles.ResizeRedraw, true);
            this.AutoScroll = true; // Bật thanh cuộn tự động khi đời quá sâu
        }

        private MemberNode _root;
        public MemberNode Root
        {
            get => _root;
            set
            {
                _root = value;
                UpdateCanvasSize();
                Invalidate();
            }
        }

        // Khóa cố định các thông số kích thước từ code gốc của bạn
        private const int NodeW = 130;
        private const int NodeH = 70;
        private const int PartnerGap = 50;
        private const int SpacingH = 60;
        private const int SpacingV = 110;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Root == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Dịch chuyển hệ tọa độ Graphics theo vị trí thanh cuộn cuộn chuột (Scroll)
            g.TranslateTransform(this.AutoScrollPosition.X, this.AutoScrollPosition.Y);

            // BƯỚC 1: Tính toán lại tọa độ động cho toàn bộ cây (Vô hạn đời không đè nhau)
            CalculateTreePositions(Root, 20, 20);

            // BƯỚC 2: Vẽ đường nối và các ô thành viên dựa trên tọa độ đã tính
            DrawFamilyTree(g, Root);
        }

        /// <summary>
        /// THUẬT TOÁN ĐỆ QUY GIỮ NGUYÊN VỊ TRÍ THÀNH VIÊN CHÍNH KHI THÊM NHIỀU CON
        /// </summary>
        private int CalculateTreePositions(MemberNode node, int currentX, int currentY)
        {
            if (node == null) return currentX;

            // Chiều rộng của cặp đôi (Thành viên chính + Vợ/Chồng)
            int coupleWidth = NodeW + (node.Partner != null ? PartnerGap + NodeW : 0);

            // GÁN VỊ TRÍ CỐ ĐỊNH CHO THÀNH VIÊN CHÍNH NGAY TỪ ĐẦU (Không phụ thuộc vào dàn con)
            node.Position = new Point(currentX, currentY);

            // TRƯỜNG HỢP 1: NẾU KHÔNG CÓ CON (NÚT LÁ)
            if (node.Children == null || node.Children.Count == 0)
            {
                // Trả về vị trí biên phải để người đứng cạnh ở đời này tiếp tục sử dụng
                return currentX + coupleWidth + SpacingH;
            }

            // TRƯỜNG HỢP 2: NẾU CÓ CON
            int childY = currentY + NodeH + SpacingV;

            // Dàn con sẽ bắt đầu xuất phát thẳng hàng với góc trái của Cha
            int nextX = currentX;

            for (int i = 0; i < node.Children.Count; i++)
            {
                // Đệ quy đẩy từng đứa con lùi dần sang bên phải
                nextX = CalculateTreePositions(node.Children[i], nextX, childY);
            }

            // Biên bên phải lớn nhất là khoảng cách rộng nhất giữa vùng của Cha hoặc vùng của Dàn con chiếm dụng
            int parentRightBoundary = currentX + coupleWidth + SpacingH;

            return Math.Max(nextX, parentRightBoundary);
        }

        /// <summary>
        /// THUẬT TOÁN ĐỆ QUY 2: Thực hiện công đoạn vẽ đồ họa và đi dây gia phả
        /// </summary>
        private void DrawFamilyTree(Graphics g, MemberNode node)
        {
            if (node == null) return;

            // Dây nối mặc định cho các nhánh thứ, con gái (Màu xám)
            Pen penLineNormal = new Pen(Color.FromArgb(120, 120, 120), 2);

            // Dây nối ĐÍCH TỬ - ĐÍCH TÔN (Màu vàng Gold, dày hơn để làm nổi bật dòng trưởng)
            Pen penLineGold = new Pen(Color.FromArgb(255, 215, 0), 3);

            Font font = new Font("Segoe UI", 9, FontStyle.Bold);
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            int x = node.Position.X;
            int y = node.Position.Y;

            // ============================================================
            // 1. VẼ THÀNH VIÊN CHÍNH
            // ============================================================
            Rectangle rectMain = new Rectangle(x, y, NodeW, NodeH);
            Brush brushMain = node.DaMat ? new SolidBrush(Color.FromArgb(225, 225, 225)) : (node.GioiTinh == "Nam" ? Brushes.AliceBlue : Brushes.MistyRose);
            Pen penBorderMain = node.DaMat ? (node.GioiTinh == "Nam" ? new Pen(Color.SteelBlue, 2.5f) : new Pen(Color.PaleVioletRed, 2.5f)) : new Pen(Color.Black, 1);

            g.FillRectangle(brushMain, rectMain);
            g.DrawRectangle(penBorderMain, rectMain);
            g.DrawString(node.HoTen, font, Brushes.Black, rectMain, sf);

            if (node.DaMat)
            {
                Point[] ribbon = { new Point(x, y), new Point(x + 15, y), new Point(x, y + 15) };
                g.FillPolygon(Brushes.Black, ribbon);
            }

            // ĐẶT TẠI ĐÂY: Điểm xuất phát dây LUÔN LUÔN nằm ở CHÍNH GIỮA ĐÁY của ô thành viên chính
            Point parentWireAnchor = new Point(x + NodeW / 2, y + NodeH);

            // ============================================================
            // 2. VẼ VỢ / CHỒNG (PARTNER)
            // ============================================================
            if (node.Partner != null)
            {
                int pX = x + NodeW + PartnerGap;
                Rectangle rectPartner = new Rectangle(pX, y, NodeW, NodeH);

                Brush brushPartner = node.Partner.DaMat ? new SolidBrush(Color.FromArgb(225, 225, 225)) : (node.Partner.GioiTinh == "Nam" ? Brushes.AliceBlue : Brushes.MistyRose);
                Pen penBorderPartner = node.Partner.DaMat ? (node.Partner.GioiTinh == "Nam" ? new Pen(Color.SteelBlue, 2.5f) : new Pen(Color.PaleVioletRed, 2.5f)) : new Pen(Color.Black, 1);

                g.FillRectangle(brushPartner, rectPartner);
                g.DrawRectangle(penBorderPartner, rectPartner);
                g.DrawString(node.Partner.HoTen, font, Brushes.Black, rectPartner, sf);

                if (node.Partner.DaMat)
                {
                    Point[] pRibbon = { new Point(pX, y), new Point(pX + 15, y), new Point(pX, y + 15) };
                    g.FillPolygon(Brushes.Black, pRibbon);
                }

                // Vẽ đường ngang kết nối hôn nhân giữa thành viên chính và vợ/chồng (Giữ nguyên nét vẽ mối quan hệ)
                g.DrawLine(penLineNormal, x + NodeW, y + NodeH / 2, pX, y + NodeH / 2);

                if (node.Partner.DaMat)
                {
                    if (brushPartner != null) brushPartner.Dispose();
                    if (penBorderPartner != null) penBorderPartner.Dispose();
                }
            }

            // ============================================================
            // 3. ĐI DÂY KẾT NỐI VUÔNG GÓC XUỐNG CÁC CON (MẠCH ĐÍCH TỬ)
            // ============================================================
            if (node.Children != null && node.Children.Count > 0)
            {
                int midY = y + NodeH + (SpacingV / 2);

                // Tìm đứa con trai trưởng (Đích tử) đầu tiên để đi dây mạch chính
                MemberNode dichTuNode = node.Children.FirstOrDefault(c => c.GioiTinh == "Nam");

                // Thả dây dọc thẳng đứng từ CHÍNH GIỮA ĐÁY ô thành viên chính xuống trục ngang trung gian
                Pen penVerticalRoot = (dichTuNode != null) ? penLineGold : penLineNormal;
                g.DrawLine(penVerticalRoot, parentWireAnchor.X, parentWireAnchor.Y, parentWireAnchor.X, midY);

                foreach (var child in node.Children)
                {
                    // Điểm đón dây ở CHÍNH GIỮA ĐỈNH của ô đứa con
                    Point childTopAnchor = new Point(child.Position.X + NodeW / 2, child.Position.Y);

                    bool isDichTu = (child == dichTuNode);

                    // Đi dây rẽ nhánh vuông góc sang các con
                    if (isDichTu)
                    {
                        // Đường rẽ ngang và đường đâm thẳng xuống đầu Đích tử -> Tô màu VÀNG
                        g.DrawLine(penLineGold, parentWireAnchor.X, midY, childTopAnchor.X, midY);
                        g.DrawLine(penLineGold, childTopAnchor.X, midY, childTopAnchor.X, childTopAnchor.Y);
                    }
                    else
                    {
                        // Các con thứ hoặc con gái -> Tô màu XÁM bình thường
                        g.DrawLine(penLineNormal, parentWireAnchor.X, midY, childTopAnchor.X, midY);
                        g.DrawLine(penLineNormal, childTopAnchor.X, midY, childTopAnchor.X, childTopAnchor.Y);
                    }

                    // Gọi đệ quy vẽ tiếp các đời cháu chắt
                    DrawFamilyTree(g, child);
                }
            }

            // Giải phóng bộ nhớ thành viên chính
            if (node.DaMat) { brushMain.Dispose(); penBorderMain.Dispose(); }
            penLineNormal.Dispose();
            penLineGold.Dispose();
        }
        /// <summary>
        /// Hàm tự động cập nhật kích thước khung Canvas sinh thanh cuộn dựa trên độ sâu thực tế
        /// </summary>
        public void UpdateCanvasSize()
        {
            if (Root == null) return;

            // 1. Tính toán số đời lớn nhất thực tế (Độ sâu của cây)
            int maxGenerations = GetTreeMaxDepth(Root);

            // 2. Tính toán chiều cao cần thiết: Vị trí xuất phát (20px) + (Số đời * Khoảng cách mỗi đời) + Phần đệm bottom (150px)
            int totalHeight = 20 + (maxGenerations * (NodeH + SpacingV)) + 150;

            // 3. Đặt chiều rộng thoải mái cho các nhánh họ hàng dàn ngang
            int totalWidth = 4000;

            // ĐẶT KÍCH THƯỚC VÙNG CUỘN THỰC TẾ (Bắt buộc dùng AutoScrollMinSize thay vì gán Size)
            this.AutoScrollMinSize = new Size(totalWidth, totalHeight);

            // Yêu cầu Control vẽ lại
            this.Invalidate();
        }

        // Thêm hàm phụ trợ đếm số đời này vào nếu trong file chưa có nhé bạn
        private int GetTreeMaxDepth(MemberNode node)
        {
            if (node == null) return 0;
            int maxChildDepth = 0;
            foreach (var child in node.Children)
            {
                maxChildDepth = Math.Max(maxChildDepth, GetTreeMaxDepth(child));
            }
            return maxChildDepth + 1;
        }
    }
}