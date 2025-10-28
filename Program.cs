using System.Reflection;
using ReflectionHelper.Example;

namespace ReflectionHelper;

/// <summary>Main program class</summary>
public class Program
{
  /// <summary>
  /// Main entry point
  /// </summary>
  public static void Main()
  {
    var props = GetProps<Config>();
    foreach (var prop in props)
    {
      Console.WriteLine($"{prop.Name} type {prop.GetType()} {ReadPropertyComment<Config>(prop.Name)}");
    }
  }

  /// <summary>
  /// Get properties from class
  /// </summary>
  /// <typeparam name="T">Type to read property from</typeparam>
  /// <returns>Properties of class</returns>
  public static PropertyInfo[] GetProps<T>() where T : class
  {
    return typeof(T).GetProperties();
  }

  /// <summary>
  /// Get attributes from class
  /// </summary>
  /// <typeparam name="T">Type to read attribute from</typeparam>
  public static Attribute[] GetAttributesFromClass<T>() where T : class
  {
    return Attribute.GetCustomAttributes(typeof(T));
  }

  /// <summary>
  /// Get attributes from property
  /// </summary>
  /// <typeparam name="T">Type to read attribute from</typeparam>
  /// <param name="prop">Property name to read attribute from</param>
  /// <returns>Attributes of property</returns>
  /// <exception cref="ArgumentException">Throw when property not found on type</exception>
  public static Attribute[] GetAttributesFromProp<T>(string prop) where T : class
  {
    PropertyInfo propInfo = typeof(T).GetProperty(prop) ?? throw new ArgumentException($"Property {prop} not found on type {typeof(T).Name}");
    return [.. propInfo.GetCustomAttributes()];
  }

  /// <summary>Read class comment</summary>
  /// <typeparam name="T">Type to read comment from</typeparam>
  public static string? ReadClassComment<T>() where T : class
  {
    var asm = Assembly.GetExecutingAssembly();
    string xmlPath = Path.Combine(Path.GetDirectoryName(asm.Location)!, $"{asm.GetName().Name}.xml");
    var reader = new XmlDocReader(xmlPath);
    return reader.GetTypeSummary(typeof(T));
  }

  /// <summary>Read property comment</summary>
  /// <typeparam name="T">Type to read comment from</typeparam>
  /// <param name="prop">Property name to read comment from</param>
  public static string? ReadPropertyComment<T>(string prop) where T : class
  {
    var asm = Assembly.GetExecutingAssembly();
    string xmlPath = Path.Combine(Path.GetDirectoryName(asm.Location)!, $"{asm.GetName().Name}.xml");
    var reader = new XmlDocReader(xmlPath);
    PropertyInfo propInfo = typeof(T).GetProperty(prop) ?? throw new ArgumentException($"Property {prop} not found on type {typeof(T).Name}");
    return reader.GetPropertySummary(propInfo);
  }
}
