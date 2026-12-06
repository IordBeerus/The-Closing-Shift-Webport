using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class SaveableField : Attribute
{
	public string CustomKey;

	public SaveableField(string customkey = "")
	{
		CustomKey = customkey;
	}
}
