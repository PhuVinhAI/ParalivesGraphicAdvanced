namespace UnityEngine.UIElements;

internal static class ListViewDraggerExtension
{
	public static ListView.RecycledItem GetRecycledItemFromIndex(this ListView listView, int index)
	{
		foreach (ListView.RecycledItem item in listView.Pool)
		{
			if (item.index.Equals(index))
			{
				return item;
			}
		}
		return null;
	}
}
