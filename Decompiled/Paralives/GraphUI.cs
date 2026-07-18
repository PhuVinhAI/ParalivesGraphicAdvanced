using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class GraphUI : MonoBehaviour
{
	public delegate string NumberFormatter(float value);

	[Header("Title Panel")]
	public GameObject PanelTitle;

	public TextMeshProUGUI LabelTitle;

	[Header("Graph Panel")]
	public RectTransform PanelGraph;

	public RectTransform LineModel;

	[Header("Legend Panel")]
	public GameObject PanelLegend;

	public TextMeshProUGUI LabelLegend;

	[Header("Axis")]
	public TextMeshProUGUI LabelAxisModel;

	private List<GraphData> _graphData = new List<GraphData>();

	private List<RectTransform> _lines = new List<RectTransform>();

	private List<TextMeshProUGUI> _axisTexts = new List<TextMeshProUGUI>();

	private bool _isDirty;

	private Vector2 _lastViewRectSize;

	public float MinX { get; set; }

	public float MaxX { get; set; } = float.MaxValue;

	public int MaxRecentDataCount { get; set; } = -1;

	public float MaxY { get; set; }

	public int WantedLabelCount => 4;

	private event NumberFormatter OnFormat;

	public void SetNumberFormatter(NumberFormatter methode)
	{
		this.OnFormat = methode;
	}

	private void Start()
	{
		LineModel.gameObject.SetActive(value: false);
		LabelAxisModel.gameObject.SetActive(value: false);
	}

	public void ClearData()
	{
		_graphData.Clear();
		_isDirty = true;
	}

	public void AddData(GraphData data)
	{
		_graphData.Add(data);
		_isDirty = true;
	}

	private void LateUpdate()
	{
		RefreshGraph();
	}

	private void RefreshGraph()
	{
		Vector2 viewRectSize = GetViewRectSize();
		if (viewRectSize != _lastViewRectSize)
		{
			_isDirty = true;
		}
		if (!_isDirty)
		{
			return;
		}
		foreach (RectTransform line2 in _lines)
		{
			line2.gameObject.SetActive(value: false);
		}
		foreach (TextMeshProUGUI axisText3 in _axisTexts)
		{
			axisText3.gameObject.SetActive(value: false);
		}
		Rect positionRect = new Rect((0f - viewRectSize.x) / 2f, (0f - viewRectSize.y) / 2f, viewRectSize.x, viewRectSize.y);
		Dictionary<int, List<GraphData>> dictionary = new Dictionary<int, List<GraphData>>();
		foreach (GraphData graphDatum in _graphData)
		{
			if (!dictionary.ContainsKey(graphDatum.Channel))
			{
				dictionary.Add(graphDatum.Channel, new List<GraphData>());
			}
			dictionary[graphDatum.Channel].Add(graphDatum);
		}
		foreach (int key in dictionary.Keys)
		{
			List<GraphData> list = dictionary[key].OrderBy((GraphData o) => o.Coords.x).ToList();
			Rect valueRect = new Rect
			{
				xMin = float.MaxValue,
				yMin = float.MaxValue,
				xMax = float.MinValue,
				yMax = float.MinValue
			};
			int num = 0;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				float x = list[num2].Coords.x;
				float y = list[num2].Coords.y;
				if (x < MinX || x > MaxX || (MaxRecentDataCount > 0 && num >= MaxRecentDataCount))
				{
					list.RemoveAt(num2);
				}
				else
				{
					if (x < valueRect.xMin)
					{
						valueRect.xMin = x;
					}
					if (x > valueRect.xMax)
					{
						valueRect.xMax = x;
					}
					if (y < valueRect.yMin)
					{
						valueRect.yMin = y;
					}
					if (y > valueRect.yMax)
					{
						valueRect.yMax = y;
					}
					num++;
				}
			}
			valueRect.yMin = Mathf.Min(valueRect.yMin, 0f);
			if (MaxY > 0f)
			{
				valueRect.yMax = Mathf.Max(valueRect.yMax, MaxY);
			}
			float appropriateYAxisInterval = GetAppropriateYAxisInterval(valueRect.yMin, valueRect.yMax);
			valueRect.yMax = Mathf.Max(valueRect.yMax, appropriateYAxisInterval * (float)WantedLabelCount);
			valueRect.width = Mathf.Max(valueRect.width, 0.001f);
			valueRect.height = Mathf.Max(valueRect.height, 0.001f);
			for (int num3 = 1; num3 < list.Count; num3++)
			{
				GraphData graphData = list[num3 - 1];
				GraphData graphData2 = list[num3];
				Vector2 vector = ValuePositionToRectPosition(graphData.Coords, valueRect, positionRect);
				Vector2 vector2 = ValuePositionToRectPosition(graphData2.Coords, valueRect, positionRect);
				Vector2 vector3 = vector2 - vector;
				RectTransform line = GetLine();
				line.sizeDelta = new Vector2(Vector2.Distance(vector, vector2), line.sizeDelta.y);
				line.localPosition = Vector3.Lerp(vector, vector2, 0.5f);
				line.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(vector3.y, vector3.x) * 57.29578f);
			}
			foreach (GraphData item in list)
			{
				TextMeshProUGUI axisText = GetAxisText();
				axisText.alignment = TextAlignmentOptions.Midline;
				axisText.text = ((this.OnFormat == null) ? item.Coords.x.ToString() : this.OnFormat(item.Coords.x));
				axisText.transform.localPosition = ValuePositionToRectPosition(new Vector2(item.Coords.x, valueRect.yMin), valueRect, positionRect) + new Vector2(0f, -25f);
			}
			int num4 = Mathf.FloorToInt((valueRect.yMax - valueRect.yMin) / appropriateYAxisInterval) + 1;
			for (int num5 = 0; num5 < num4; num5++)
			{
				float num6 = valueRect.yMin + (float)num5 * appropriateYAxisInterval;
				TextMeshProUGUI axisText2 = GetAxisText();
				axisText2.alignment = TextAlignmentOptions.MidlineRight;
				axisText2.text = ((this.OnFormat == null) ? num6.ToString() : this.OnFormat(num6));
				axisText2.transform.localPosition = ValuePositionToRectPosition(new Vector2(valueRect.xMin, num6), valueRect, positionRect) + new Vector2(-52f, 0f);
			}
		}
		_isDirty = false;
		_lastViewRectSize = viewRectSize;
	}

	private Vector2 GetViewRectSize()
	{
		Vector3[] array = new Vector3[4];
		PanelGraph.GetLocalCorners(array);
		return array[2] - array[0];
	}

	private Vector2 ValuePositionToRectPosition(Vector2 coords, Rect valueRect, Rect positionRect)
	{
		float num = (coords.x - valueRect.xMin) / valueRect.width;
		float num2 = (coords.y - valueRect.yMin) / valueRect.height;
		return new Vector2(positionRect.xMin + positionRect.width * num, positionRect.yMin + positionRect.height * num2);
	}

	private float GetAppropriateYAxisInterval(float minY, float maxY)
	{
		float num = (maxY - minY) / (float)WantedLabelCount;
		float p = Mathf.Ceil(Mathf.Log10(num));
		float num2 = num / Mathf.Pow(10f, p);
		if (num2 <= 0.1f)
		{
			num2 = 0.1f;
		}
		else if (num2 <= 0.2f)
		{
			num2 = 0.2f;
		}
		else if (num2 <= 0.25f)
		{
			num2 = 0.25f;
		}
		else if (num2 <= 0.3f)
		{
			num2 = 0.3f;
		}
		else if (num2 <= 0.4f)
		{
			num2 = 0.4f;
		}
		else if (num2 <= 0.5f)
		{
			num2 = 0.5f;
		}
		else if (num2 <= 0.6f)
		{
			num2 = 0.6f;
		}
		else if (num2 <= 0.7f)
		{
			num2 = 0.7f;
		}
		else if (num2 <= 0.75f)
		{
			num2 = 0.75f;
		}
		else if (num2 <= 0.8f)
		{
			num2 = 0.8f;
		}
		else if (num2 <= 0.9f)
		{
			num2 = 0.9f;
		}
		else if (num2 <= 1f)
		{
			num2 = 1f;
		}
		return num2 * Mathf.Pow(10f, p);
	}

	private RectTransform GetLine()
	{
		foreach (RectTransform line in _lines)
		{
			if (!line.gameObject.activeInHierarchy)
			{
				line.gameObject.SetActive(value: true);
				return line;
			}
		}
		RectTransform rectTransform = Object.Instantiate(LineModel);
		rectTransform.gameObject.SetActive(value: true);
		rectTransform.SetParent(LineModel.parent);
		rectTransform.localScale = Vector3.one;
		rectTransform.localPosition = Vector3.zero;
		_lines.Add(rectTransform);
		return rectTransform;
	}

	private TextMeshProUGUI GetAxisText()
	{
		foreach (TextMeshProUGUI axisText in _axisTexts)
		{
			if (!axisText.gameObject.activeInHierarchy)
			{
				axisText.gameObject.SetActive(value: true);
				return axisText;
			}
		}
		TextMeshProUGUI component = Object.Instantiate(LabelAxisModel).GetComponent<TextMeshProUGUI>();
		component.gameObject.SetActive(value: true);
		component.transform.SetParent(LineModel.parent);
		component.transform.localScale = Vector3.one;
		component.transform.localPosition = Vector3.zero;
		_axisTexts.Add(component);
		return component;
	}
}
