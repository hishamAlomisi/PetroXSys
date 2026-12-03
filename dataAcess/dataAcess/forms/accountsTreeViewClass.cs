using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace dataAcess.forms
{
	public class accountsTreeViewClass
	{
		private readonly TreeView treeView;

		private readonly bool checkNodes;

		private readonly bool checkGeneral;

		private bool updatingChecks;

		public string checkedAccounts = "0";

		public accountsTreeViewClass(ref TreeView treeView, bool isCheckBoxes = false, bool checkGeneral = false, bool loadImmediately = true)
		{
			checkNodes = isCheckBoxes;
			this.treeView = treeView;
			this.treeView.CheckBoxes = isCheckBoxes;
			this.checkGeneral = checkGeneral;
			if (loadImmediately)
			{
				getTreeNode();
			}
			if (checkNodes)
			{
				this.treeView.AfterCheck += onNodeChecked;
			}
		}

		public void getTreeNode(string branchID = "0")
		{
			try
			{
				getTreeNode(Requests.getData(stringClass.getAccountsQuery(branchID)));
			}
			catch
			{
			}
			finally
			{
				checkedAccounts = getCheckedAccounts();
			}
		}

		public void getTreeNode(DataTable accounts)
		{
			if (accounts == null)
			{
				throw new ArgumentNullException("accounts");
			}
			DataRow[] array = accounts.Select("fatherNumber=0 and accountNumber<>0");
			using (DataView children = new DataView(accounts, "", "fatherID", DataViewRowState.CurrentRows))
			{
				TreeNode treeNode = new TreeNode("شجرة الحسابات");
				treeNode.Tag = "0";
				treeNode.Checked = checkNodes;
				treeNode.ImageIndex = 0;
				DataRow[] array2 = array;
				foreach (DataRow row in array2)
				{
					treeNode.Nodes.Add(createAccountNode(row, children));
				}
				updatingChecks = true;
				treeView.BeginUpdate();
				try
				{
					treeView.Nodes.Clear();
					treeView.Nodes.Add(treeNode);
					treeNode.Expand();
				}
				finally
				{
					treeView.EndUpdate();
					updatingChecks = false;
					checkedAccounts = getCheckedAccounts();
				}
			}
		}

		private TreeNode createAccountNode(DataRow row, DataView children)
		{
			TreeNode treeNode = new TreeNode(row["accountNumber"].ToString() + " - " + row["accountName"].ToString());
			treeNode.Tag = row["id"].ToString();
			treeNode.Checked = checkNodes;
			bool flag = row["accounttype"].ToString().Trim() == "رئيسي";
			treeNode.ImageIndex = ((!flag) ? 1 : 0);
			if (flag)
			{
				DataRowView[] array = children.FindRows(treeNode.Tag);
				foreach (DataRowView dataRowView in array)
				{
					treeNode.Nodes.Add(createAccountNode(dataRowView.Row, children));
				}
			}
			return treeNode;
		}

		private void onNodeChecked(object sender, TreeViewEventArgs e)
		{
			if (updatingChecks)
			{
				return;
			}
			updatingChecks = true;
			treeView.BeginUpdate();
			try
			{
				if (e.Action != TreeViewAction.Unknown && e.Node.Nodes.Count > 0)
				{
					CheckAllChildNodes(e.Node, e.Node.Checked);
				}
				TreeNode treeNode = e.Node;
				while (treeNode.Parent != null)
				{
					if (treeNode.Checked)
					{
						treeNode.Parent.Checked = true;
					}
					treeNode = treeNode.Parent;
				}
			}
			finally
			{
				treeView.EndUpdate();
				updatingChecks = false;
				checkedAccounts = getCheckedAccounts();
			}
		}

		private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
		{
			foreach (TreeNode node in treeNode.Nodes)
			{
				node.Checked = nodeChecked;
				if (node.Nodes.Count > 0)
				{
					CheckAllChildNodes(node, nodeChecked);
				}
			}
		}

		private string getCheckedAccounts()
		{
			StringBuilder stringBuilder = new StringBuilder("0");
			if (treeView.Nodes.Count > 0)
			{
				appendCheckedAccounts(treeView.Nodes[0], stringBuilder);
			}
			return stringBuilder.ToString();
		}

		private void appendCheckedAccounts(TreeNode parent, StringBuilder accounts)
		{
			foreach (TreeNode node in parent.Nodes)
			{
				bool flag = node.Nodes.Count > 0;
				if (node.Checked && (!flag || checkGeneral))
				{
					accounts.Append(',');
					accounts.Append((node.Tag != null && node.Tag.ToString() != "") ? node.Tag : "0");
				}
				if (flag)
				{
					appendCheckedAccounts(node, accounts);
				}
			}
		}
	}
}
