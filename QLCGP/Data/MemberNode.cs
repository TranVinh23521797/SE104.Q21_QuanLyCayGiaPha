using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCGP.Data
{
    public class MemberNode
    {
        public int ID { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public MemberNode Partner { get; set; }
        public List<MemberNode> Children { get; set; } = new List<MemberNode>();
        public bool DaMat { get; set; }
        public Point Position { get; internal set; }

        public int GetTotalWidth(int nodeW, int spacingH, int partnerGap)
        {
            int rootSize = nodeW + (Partner != null ? partnerGap + nodeW : 0);
            if (Children.Count == 0) return rootSize + 20;
            int childrenTotalWidth = 0;
            foreach (var child in Children)
            {
                childrenTotalWidth += child.GetTotalWidth(nodeW, spacingH, partnerGap);
            }
            childrenTotalWidth += (Children.Count - 1) * spacingH;
            return Math.Max(rootSize, childrenTotalWidth);
        }

        public MemberNode(int id, string hoTen, string gioiTinh)
        {
            ID = id; HoTen = hoTen; GioiTinh = gioiTinh;
        }
        public int GetRequiredWidth(int nodeW, int spacingH, int partnerGap)
        {
            int myWidth = nodeW + (Partner != null ? partnerGap + nodeW : 0);

            if (Children.Count == 0) return myWidth;
            int childrenWidth = 0;
            foreach (var child in Children)
            {
                childrenWidth += child.GetRequiredWidth(nodeW, spacingH, partnerGap);
            }
            childrenWidth += (Children.Count - 1) * spacingH;
            return Math.Max(myWidth, childrenWidth);
        }
    }
}
