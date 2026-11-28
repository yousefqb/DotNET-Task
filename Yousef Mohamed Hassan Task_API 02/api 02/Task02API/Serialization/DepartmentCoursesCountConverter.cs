using System.Text.Json;
using System.Text.Json.Serialization;
using Task02API.Entities;

namespace Task02API.Serialization
{
    public class DepartmentCoursesCountConverter : JsonConverter<Department>
    {
        public override Department? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }

        public override void Write(Utf8JsonWriter writer, Department value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("deptName", value.Name);
            writer.WriteNumber("coursesCount", value.Courses?.Count ?? 0);
            writer.WriteEndObject();
        }
    }
}
