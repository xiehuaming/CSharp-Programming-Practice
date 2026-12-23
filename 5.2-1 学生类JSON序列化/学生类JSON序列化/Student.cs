using System.Text.Json.Serialization;

namespace JSONSerializationofStudentClass
{
    public class Student
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("student_id")]
        public string StudentId { get; set; }

        [JsonPropertyName("age")]
        public int Age { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, StudentId: {StudentId}, " +
                $"Age: {Age}, Score: {Score:F3}";
        }
    }
}
