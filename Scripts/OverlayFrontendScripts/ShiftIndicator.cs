// SPDX-License-Identifier: GPL-3.0-or-later
// SPDX-FileCopyrightText: 2026 Brainbowbash
using Godot;
namespace OverlayUI;
public partial class ShiftIndicator : Control
{
	private Polygon2D shiftUp;
	private Polygon2D shiftDown;

	private Polygon2D shiftUpCompositeLow;
	private Polygon2D shiftUpCompositeHigh;

	private Polygon2D shiftDownCompositeLow;
	private Polygon2D shiftDownCompositeHigh;

	private ShaderMaterial shiftUpShader;
	private ShaderMaterial shiftDownShader;

	private bool shown;

	private Enums.ArrowStyleType arrowStyle;
	public override void _Ready()
	{
		shiftUp = (Polygon2D)FindChild("ShiftUpArrow", true);
		shiftDown = (Polygon2D)FindChild("ShiftDownArrow", true);

		shiftUpCompositeHigh = (Polygon2D)FindChild("ShiftUpArrowCompositeHigh",true);
        shiftUpCompositeLow = (Polygon2D)FindChild("ShiftUpArrowCompositeLow", true);

        shiftDownCompositeHigh = (Polygon2D)FindChild("ShiftDownArrowCompositeHigh", true);
        shiftDownCompositeLow = (Polygon2D)FindChild("ShiftDownArrowCompositeLow", true);

		shiftUpShader = (ShaderMaterial)shiftUp.Material;
		shiftDownShader = (ShaderMaterial)shiftDown.Material;

        Display(false);
	}

	public void Display(bool show)
	{
		shown = show;
		if (show)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	public void SetArrowStyle(Enums.ArrowStyleType type)
	{
        switch (arrowStyle)
        {
            default:
            case Enums.ArrowStyleType.Simple:
            case Enums.ArrowStyleType.Fade:
                shiftUpCompositeHigh.Hide();
                shiftDownCompositeHigh.Hide();
                shiftUpCompositeLow.Hide();
                shiftDownCompositeLow.Hide();
                break;

            case Enums.ArrowStyleType.Two_Segment:
                shiftDown.Hide();
                shiftUp.Hide();
                break;
        }
		arrowStyle = type;
    }

	public void UpdateShiftArrow(float direction)
	{
		if (!shown) return;


		shiftUpShader.SetShaderParameter("shift_amount", direction*1.5f - 0.5f);
		shiftDownShader.SetShaderParameter("shift_amount", -(direction*1.5f + 0.5f));


		int direction_state = 0;

		switch (arrowStyle)
		{
			default:
			case Enums.ArrowStyleType.Simple:
				shiftUpCompositeHigh.Hide();
				shiftDownCompositeHigh.Hide();
				shiftUpCompositeLow.Hide();
				shiftDownCompositeLow.Hide();

				direction_state = (int)direction;

                switch (direction_state)
                {
                    case 1:
                        shiftDown.Hide();
                        shiftUp.Show();
                        break;

                    case -1:
                        shiftUp.Hide();
                        shiftDown.Show();
                        break;

                    case 0:
                    default:
                        shiftDown.Hide();
                        shiftUp.Hide();
                        break;
                }

                break;

			case Enums.ArrowStyleType.Two_Segment:
				shiftDown.Hide();
				shiftUp.Hide();


				direction_state = direction switch
                {
                    > 0.99f => 2,
                    > 0.8f => 1,
                    < -0.99f => -2,
                    < -0.8f => -1,
                    _ => 0,
                };
                switch (direction_state)
                {
                    case -2:
                        shiftDownCompositeHigh.Show();
                        shiftDownCompositeLow.Show();
                        shiftUpCompositeLow.Hide();
                        shiftUpCompositeHigh.Hide();
                        break;

                    case -1:
                        shiftDownCompositeHigh.Hide();
                        shiftDownCompositeLow.Show();
                        shiftUpCompositeLow.Hide();
                        shiftUpCompositeHigh.Hide();
                        break;

                    case 0:
                    default:
                        shiftDownCompositeHigh.Hide();
                        shiftDownCompositeLow.Hide();
                        shiftUpCompositeLow.Hide();
                        shiftUpCompositeHigh.Hide();
                        break;

                    case 1:
                        shiftDownCompositeHigh.Hide();
                        shiftDownCompositeLow.Hide();
                        shiftUpCompositeLow.Show();
                        shiftUpCompositeHigh.Hide();
                        break;

                    case 2:
                        shiftDownCompositeHigh.Hide();
                        shiftDownCompositeLow.Hide();
                        shiftUpCompositeLow.Show();
                        shiftUpCompositeHigh.Show();
                        break;
                }
                break;


            case Enums.ArrowStyleType.Fade:
                shiftDown.Show();
                shiftUp.Show();
                break;
        }
        
	}
}
