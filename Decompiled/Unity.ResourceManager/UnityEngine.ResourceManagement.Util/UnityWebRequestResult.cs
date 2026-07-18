using System.Text;
using UnityEngine.Networking;

namespace UnityEngine.ResourceManagement.Util;

public class UnityWebRequestResult
{
	public string Error { get; }

	public long ResponseCode { get; }

	public UnityWebRequest.Result Result { get; }

	public string Method { get; }

	public string Url { get; }

	public UnityWebRequestResult(UnityWebRequest request)
	{
		string text = request.error;
		if (request.result == UnityWebRequest.Result.DataProcessingError && request.downloadHandler != null)
		{
			text = text + " : " + request.downloadHandler.error;
		}
		Result = request.result;
		Error = text;
		ResponseCode = request.responseCode;
		Method = request.method;
		Url = request.url;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"{Result} : {Error}");
		if (ResponseCode > 0)
		{
			stringBuilder.AppendLine($"ResponseCode : {ResponseCode}, Method : {Method}");
		}
		stringBuilder.AppendLine("url : " + Url);
		return stringBuilder.ToString();
	}
}
