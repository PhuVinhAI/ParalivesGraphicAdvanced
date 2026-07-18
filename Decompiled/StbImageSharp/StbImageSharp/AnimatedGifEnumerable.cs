using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace StbImageSharp;

internal class AnimatedGifEnumerable : IEnumerable<AnimatedFrameResult>, IEnumerable
{
	private readonly Stream _input;

	public ColorComponents ColorComponents { get; }

	public AnimatedGifEnumerable(Stream input, ColorComponents colorComponents)
	{
		_input = input;
		ColorComponents = colorComponents;
	}

	public IEnumerator<AnimatedFrameResult> GetEnumerator()
	{
		return new AnimatedGifEnumerator(_input, ColorComponents);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
