using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIResults : UIContainer
{
	[Header("References")]
	public UIList ResultsList;

	public IEnumerator ShowResults(List<OutcomeResultData> results, float timePerOutcome, RectTransform container, float delay, ResultCounter counter)
	{
		yield return new WaitForSecondsRealtime(delay);
		int index = 0;
		foreach (OutcomeResultData result in results)
		{
			ResultsList.GetOrReplaceItemAtIndex<UIResultItem>(index++).ShowResult(result, counter.Counter++);
			LayoutRebuilder.ForceRebuildLayoutImmediate(container);
			yield return new WaitForSecondsRealtime(timePerOutcome / (float)results.Count);
		}
		ResultsList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
