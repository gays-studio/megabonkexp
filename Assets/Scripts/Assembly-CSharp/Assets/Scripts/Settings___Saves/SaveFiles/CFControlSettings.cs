using System.Collections.Generic;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
	public class CFControlSettings : CFSettings
	{
		public float sensitivity;

		public float look_smoothing;

		public float controller_sensitivity;

		public int inverted_horizontal_axis;

		public int inverted_vertical_axis;

		public int hold_crouch;

		public int hold_aim;

		public int rotate_camera_with_arrow_keys;

		public int select_upgrades_with_number_keys;

		public string keyboard_move_forward;

		public string keyboard_move_backward;

		public string keyboard_move_left;

		public string keyboard_move_right;

		public string keyboard_jump;

		public string keyboard_interact;

		public string keyboard_slide;

		public string keyboard_aim;

		public string keyboard_quick_reset;

		public string map_overlay;

		public int controller;

		public float controller_vibration;

		public string controller_jump;

		public string controller_interact;

		public string controller_slide;

		public string controller_aim;

		public string controller_quick_reset;

		public string controller_map_overlay;

		public int pause_on_controller_disconnect;

		public int space_navigation;

		public int horizontal_navigation;

		public string keyboard_jump_ignore_extra_jumps;

		public string keyboard_hold_to_wallrun;

		public List<SettingHeader> GetHeaders()
		{
			return new List<SettingHeader>
			{
				new SettingHeader(0, "GENERAL"),
				new SettingHeader(9, "KEYBOARD INPUT"),
				new SettingHeader(19, "CONTROLLER INPUT"),
				new SettingHeader(27, "EXTRA"),
				new SettingHeader(30, "ADVANCED")
			};
		}

		public CFControlSettings()
		{
			sensitivity = 1f;
			look_smoothing = 0.6f;
			controller_sensitivity = 3.2f;
			hold_crouch = 1;
			select_upgrades_with_number_keys = 1;
			keyboard_move_forward = "Move Vertical";
			keyboard_move_backward = "Move Vertical";
			keyboard_move_left = "Move Horizontal";
			keyboard_move_right = "Move Horizontal";
			keyboard_jump = "Jump";
			keyboard_interact = "Interact";
			keyboard_slide = "Slide";
			keyboard_aim = "Aim";
			keyboard_quick_reset = "QuickReset";
			map_overlay = "MapOverlay";
			controller_vibration = 1f;
			controller_jump = "Jump";
			controller_interact = "Interact";
			controller_slide = "Slide";
			controller_aim = "Aim";
			controller_quick_reset = "QuickReset";
			controller_map_overlay = "MapOverlay";
			pause_on_controller_disconnect = 1;
			space_navigation = 1;
			keyboard_jump_ignore_extra_jumps = "Jump Bhop";
			keyboard_hold_to_wallrun = "Wallrun";
		}
	}
}
