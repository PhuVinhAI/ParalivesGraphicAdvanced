using System.Collections.Generic;

public struct OutcomeResult
{
	public OutcomeResultTypes ResultType;

	public List<OutcomeResultData> ResultData;

	public List<OutcomeResult> SubResults;

	public List<OutcomeResultData> GetResultData()
	{
		if (ResultData == null && SubResults == null)
		{
			return null;
		}
		List<OutcomeResultData> list = new List<OutcomeResultData>();
		if (ResultData != null)
		{
			list.AddRange(ResultData);
		}
		if (SubResults != null)
		{
			foreach (OutcomeResult subResult in SubResults)
			{
				List<OutcomeResultData> resultData = subResult.GetResultData();
				if (resultData != null)
				{
					list.AddRange(resultData);
				}
			}
		}
		return list;
	}
}
