using System.Windows.Forms;

namespace Station_System.PL
{
	public sealed class PetroXScreenCommand
	{
		public ToolStripMenuItem Item { get; private set; }

		public string Caption { get; private set; }

		public string Path { get; private set; }

		public bool CanOpen
		{
			get
			{
				for (ToolStripItem toolStripItem = Item; toolStripItem != null; toolStripItem = toolStripItem.OwnerItem)
				{
					if (!toolStripItem.Available || !toolStripItem.Enabled)
					{
						return false;
					}
				}
				return Item.Owner != null && Item.Owner.Enabled;
			}
		}

		internal PetroXScreenCommand(ToolStripMenuItem item, string path)
		{
			Item = item;
			Caption = item.Text.Replace("&", "").Replace("ـ", "");
			Path = path;
		}

		public override string ToString()
		{
			return Caption;
		}

		public bool Open()
		{
			if (!CanOpen)
			{
				return false;
			}
			Item.PerformClick();
			return true;
		}
	}
}
