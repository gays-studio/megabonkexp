using System;

public class DebugCommand : DebugCommandBase
{
	private Action command;

	public DebugCommand(string id, string description, string format, Type commandType, Action command)
		: base(id, description, format, commandType)
	{
		this.command = command;
	}

	public void Invoke()
	{
		command.Invoke();
	}
}
public class DebugCommand<T> : DebugCommandBase
{
	private Action<T> command;

	public DebugCommand(string id, string description, string format, Type commandType, Action<T> command)
		: base(id, description, format, commandType)
	{
		this.command = command;
	}

	public void Invoke(T value)
	{
		command.Invoke(value);
	}
}
