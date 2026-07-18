using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Hebron.Runtime;

namespace StbImageSharp;

internal class AnimatedGifEnumerator : IEnumerator<AnimatedFrameResult>, IDisposable, IEnumerator
{
	private readonly StbImage.stbi__context _context;

	private StbImage.stbi__gif _gif;

	public ColorComponents ColorComponents { get; }

	public AnimatedFrameResult Current { get; private set; }

	object IEnumerator.Current => Current;

	public AnimatedGifEnumerator(Stream input, ColorComponents colorComponents)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		_context = new StbImage.stbi__context(input);
		if (StbImage.stbi__gif_test(_context) == 0)
		{
			throw new Exception("Input stream is not GIF file.");
		}
		_gif = new StbImage.stbi__gif();
		ColorComponents = colorComponents;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public unsafe bool MoveNext()
	{
		int num = default(int);
		byte b = default(byte);
		byte* ptr = StbImage.stbi__gif_load_next(_context, _gif, &num, (int)ColorComponents, &b);
		if (ptr == null)
		{
			return false;
		}
		if (Current == null)
		{
			Current = new AnimatedFrameResult
			{
				Width = _gif.w,
				Height = _gif.h,
				SourceComp = (ColorComponents)num,
				Comp = ((ColorComponents == ColorComponents.Default) ? ((ColorComponents)num) : ColorComponents)
			};
			Current.Data = new byte[Current.Width * Current.Height * (int)Current.Comp];
		}
		Current.DelayInMs = _gif.delay;
		Marshal.Copy(new IntPtr(ptr), Current.Data, 0, Current.Data.Length);
		return true;
	}

	public void Reset()
	{
		throw new NotImplementedException();
	}

	~AnimatedGifEnumerator()
	{
		Dispose(disposing: false);
	}

	protected unsafe virtual void Dispose(bool disposing)
	{
		if (disposing && _gif != null)
		{
			if (_gif._out_ != null)
			{
				CRuntime.free(_gif._out_);
				_gif._out_ = null;
			}
			if (_gif.history != null)
			{
				CRuntime.free(_gif.history);
				_gif.history = null;
			}
			if (_gif.background != null)
			{
				CRuntime.free(_gif.background);
				_gif.background = null;
			}
			_gif = null;
		}
	}
}
