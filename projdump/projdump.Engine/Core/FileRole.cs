namespace projdump.Engine.Core;

// Semantic role used by Modes to filter files, independent of project type.
public enum FileRole
{
	EntryPoint,
	ApiSurface,
	Model,
	Config,
	Script,
	Data,
	Sql,
	Doc,
	Component,
	Style,
	Asset,
	Test,
	Build,
	Other,
}