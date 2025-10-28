namespace ReflectionHelper;

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

/// <summary>Read xml doc</summary>
public class XmlDocReader
{
  private readonly XDocument _xml;

  /// <summary>
  /// Constructor
  /// </summary>
  /// <param name="xmlPath">read xml doc path</param>
  /// <exception cref="FileNotFoundException">throw when xml doc not found</exception>
  public XmlDocReader(string xmlPath)
  {
    if (!File.Exists(xmlPath))
      throw new FileNotFoundException("Not Found XML Doc", xmlPath);

    _xml = XDocument.Load(xmlPath);
  }

  /// <summary>Get summary of type</summary>
  public string? GetTypeSummary(Type type)
  {
    string memberName = $"T:{type.FullName}";
    return GetSummary(memberName);
  }

  /// <summary>Get summary of property</summary>
  public string? GetPropertySummary(PropertyInfo prop)
  {
    if (prop == null)
    {
      throw new ArgumentNullException(nameof(prop));
    }

    string memberName = $"P:{prop.DeclaringType?.FullName}.{prop.Name}";
    return GetSummary(memberName);
  }

  /// <summary>Get summary of member</summary>
  private string? GetSummary(string memberName)
  {
    var member = _xml.Descendants("member")
                    .FirstOrDefault(x => (string?)x.Attribute("name") == memberName);
    return member?.Element("summary")?.Value.Trim();
  }
}
