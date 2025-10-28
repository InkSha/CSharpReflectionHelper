namespace ReflectionHelper.Example;

/// <summary>Example config class</summary>
[AttributeUsage(AttributeTargets.Property)]
public class ShortConfig(string name) : Attribute
{
  /// <summary>Example property</summary>
  public string? Name { get; set; } = name;

  /// <summary>Constructor with char parameter</summary>
  public ShortConfig(char name) : this(name.ToString())
  {
  }
}

/// <summary>Example config class</summary>
public class Config
{
  /// <summary>Name property</summary>
  [ShortConfig("N")]
  public string? Name { get; set; }

  /// <summary>Age property</summary>
  [ShortConfig("A")]
  public int Age { get; set; }
}
