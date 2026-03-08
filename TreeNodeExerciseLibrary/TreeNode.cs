using System.Runtime.CompilerServices;
using System.Text;

namespace TreeNodeExerciseLibrary
{
    public class TreeNode<T>
    {
        public T Value { get; set; }
        public List<TreeNode<T>> Children { get; set; }

        public TreeNode()
        {
            Children = new List<TreeNode<T>>();
        }

        public string ToVisualTextFormat(int level)
        {
            StringBuilder treeToVisualText = new StringBuilder(new string('-', level));
            treeToVisualText.AppendLine(Value?.ToString());

            if (this.Children.Count == 0)
                return treeToVisualText.ToString();

            foreach (var child in Children)
                treeToVisualText.Append(child.ToVisualTextFormat(level + 1));

            return treeToVisualText.ToString();
        }

        public string ToPairTextFormat(int level)
        {
            StringBuilder treeToPairText = new StringBuilder();

            if (level == 0)
                treeToPairText.AppendLine($"{Value} {Value}");

            foreach (var child in Children)
            {
                treeToPairText.AppendLine($"{child.Value} {Value}");

                if (child.Children.Count != 0)
                    treeToPairText.AppendLine(child.ToPairTextFormat(level + 1));
            }

            return treeToPairText.ToString();
        }
    }
}
