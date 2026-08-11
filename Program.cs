using System;
using System.Collections.Generic;
using System.Text;

namespace ChipSecuritySystem
{
	class Program
	{
		// Assumptions, chips can be flipped. So [Yellow, Blue] can be placed as [Blue,Yellow].
		static void Main(string[] args)
		{
			List<ColorChip> chips;

			if (args?.Length > 0)
			{
				chips = ParseChips(args);
				if (chips == null)
				{
					return;
				}
			}
			else
			{
				return;
			}

			Console.WriteLine("Chips in the bag:");
			foreach (var chip in chips)
			{
				Console.WriteLine($"[{chip}]");
			}
			Console.WriteLine();

			var solver = new ChipChainSolver(Color.Blue, Color.Green);
			var solution = solver.FindLongestChain(chips);

			if (solution == null)
			{
				Console.WriteLine(Constants.ErrorMessage);
			}
			else
			{
				Console.WriteLine(FormatChain(solution, Color.Blue, Color.Green));
			}
		}

		/// <summary>
		/// Parses chips from bagOfChips like "Blue,Orange"
		/// Returns List<ColorChip>
		/// </summary>
		private static List<ColorChip> ParseChips(string[] bagOfChips)
		{
			var chips = new List<ColorChip>();

			foreach (var chip in bagOfChips)
			{
				var parts = chip.Split(new[] {','} );

				if (parts.Length != 2 || !Enum.TryParse<Color>(parts[0].Trim(), true, out var sideA) || !Enum.TryParse<Color>(parts[1].Trim(), true, out var sideB))
				{
					Console.WriteLine($"Invalid chip: '{chip}'. Please provide a chip with the following colors: {string.Join(", ", Enum.GetNames(typeof(Color)))}");
					return null;
				}

				chips.Add(new ColorChip(sideA, sideB));
			}

			return chips;
		}

		private static string FormatChain(IList<ColorChip> chain, Color startMarker, Color endMarker)
		{
			var builder = new StringBuilder();
			builder.Append(startMarker);

			foreach (var chip in chain)
			{
				builder.Append($" [{chip}]");
			}

			builder.Append(" ");
			builder.Append(endMarker);
			return builder.ToString();
		}
	}

	/// <summary>
	/// Finds the longest chain of chips connecting a start marker to an end marker,
	/// where each chip's start color must match the previous chip's end color.
	/// </summary>
	public class ChipChainSolver
	{
		private readonly Color _startMarker;
		private readonly Color _endMarker;
		 
		private List<ColorChip> _chips;
		private List<bool> _isChipUsed;
		private List<ColorChip> _currentOrder;
		private List<ColorChip> _longestOrder;

		public ChipChainSolver(Color startMarker, Color endMarker)
		{
			_startMarker = startMarker;
			_endMarker = endMarker;
		}

		public List<ColorChip> FindLongestChain(List<ColorChip> bag)
		{
			if (bag == null || bag.Count == 0)
			{
				return null;
			}

			_chips = bag;

			_isChipUsed = new List<bool>();
			for (int i = 0; i < bag.Count; i++)
			{
				_isChipUsed.Add(false);
			}
			_currentOrder = new List<ColorChip>();
			_longestOrder = null;

			CheckChip(_startMarker);

			return _longestOrder;
		}

		private void CheckChip(Color currentColor)
		{
			if (currentColor == _endMarker && _currentOrder.Count > 0)
			{
				if (_longestOrder == null || _currentOrder.Count > _longestOrder.Count)
				{
					_longestOrder = new List<ColorChip>(_currentOrder);
					Console.WriteLine($"Reached {_endMarker} - new longest chain ({_longestOrder.Count} chips): {DescribeChain(_longestOrder)}");
				}
			}

			// Keep searching even after reaching the end marker: a longer chain
			// may loop through more chips and arrive at the end marker again.
			for (int i = 0; i < _chips.Count; i++)
			{
				if (_isChipUsed[i])
				{
					continue;
				}

				var chip = _chips[i];

				if (chip.StartColor == currentColor)
				{
					PlaceChip(i, chip, chip.EndColor);
				}

				// Flipped orientation; same-colored chips are identical either way.
				if (chip.EndColor == currentColor && chip.StartColor != chip.EndColor)
				{
					PlaceChip(i, new ColorChip(chip.EndColor, chip.StartColor), chip.StartColor);
				}
			}
		}

		private void PlaceChip(int chipIndex, ColorChip orientedChip, Color nextColor)
		{
			Console.WriteLine($"Place chip {chipIndex} as [{orientedChip}], moving to {nextColor}");

			_isChipUsed[chipIndex] = true;
			_currentOrder.Add(orientedChip);

			CheckChip(nextColor);

			_currentOrder.RemoveAt(_currentOrder.Count - 1);
			_isChipUsed[chipIndex] = false;

			Console.WriteLine($"Backtrack: remove [{orientedChip}]");
		}

		private static string DescribeChain(List<ColorChip> chain)
		{
			var builder = new StringBuilder();
			foreach (var chip in chain)
			{
				builder.Append($"[{chip}] ");
			}

			return builder.ToString().TrimEnd();
		}
	}
}
