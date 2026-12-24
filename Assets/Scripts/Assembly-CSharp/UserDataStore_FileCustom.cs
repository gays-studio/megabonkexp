using System.IO;
using Rewired.Data;
using UnityEngine;

public class UserDataStore_FileCustom : UserDataStore_File
{
	protected override void SetInitialValues()
	{
		base.directory = SaveManager.GetControllersDir();
		base.fileName = "controller_config.json";
		base.dataFormat = DataFormat.Text;
		Debug.Log("Rewired save path set to: " + Path.Combine(base.directory, base.fileName));
	}

	public void UpdatePath()
	{
		SetInitialValues();
	}
}
