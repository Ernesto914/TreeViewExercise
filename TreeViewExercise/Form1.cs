using TreeNodeExerciseLibrary;

namespace TreeViewExercise
{
    public partial class frmTreeView : Form
    {
        public frmTreeView()
        {
            InitializeComponent();
        }

        private void frmTreeView_Load(object sender, EventArgs e)
        {
            lblTitle.Left = this.ClientSize.Width / 2 - lblTitle.Width / 2;
        }

        private void frmTreeView_SizeChanged(object sender, EventArgs e)
        {
            lblTitle.Left = this.ClientSize.Width / 2 - lblTitle.Width / 2;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("File non trovato.", "ERRORE", MessageBoxButtons.OK);
                return;
            }

            tvTextRapresentation.Nodes.Clear();

            tvTextRapresentation.BeginUpdate();

            string[] lines = FileToString(txtFilePath.Text).Split('\n');
            int lineIndex = 0;

            TreeNode<string> treeNode = TreeFromVisualText(lines, ref lineIndex, 0);
            FillTreeView(treeNode, tvTextRapresentation.Nodes);


            tvTextRapresentation.ExpandAll();

            tvTextRapresentation.EndUpdate();
        }

        public void FillTreeView(TreeNode<string> root, TreeNodeCollection parentCollection)
        {
            TreeNode newNode = parentCollection.Add(root.Value);

            foreach (var child in root.Children)
                FillTreeView(child, newNode.Nodes);

        }

        public static string FileToString(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            return File.ReadAllText(filePath).ToString();
        }

        static int MinusCount(string line)
        {
            int count = 0;
            while (count < line.Length && line[count] == '-')
            {
                count++;
            }
            return count;
        }

        public static TreeNode<string> TreeFromVisualText(string[] lines, ref int lineIndex, int currentLevel)
        {
            string currentLine = lines[lineIndex];
            int levelFound = MinusCount(currentLine);
            string nodeName = currentLine.Substring(levelFound).Trim();


            var node = new TreeNode<string>();
            node.Value = nodeName;
            lineIndex++;


            while (lineIndex < lines.Length)
            {
                int livelloSuccessivo = MinusCount(lines[lineIndex]);

                if (livelloSuccessivo > currentLevel)
                    node.Children.Add(TreeFromVisualText(lines, ref lineIndex, currentLevel + 1));

                else if (livelloSuccessivo == currentLevel)
                    return node;

                else
                    return node;
            }

            return node;
        }
    }
}
