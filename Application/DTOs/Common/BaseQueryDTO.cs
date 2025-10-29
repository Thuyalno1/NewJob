using System.Text.Json.Serialization;

namespace Application.DTOs.Common
{
	public class BaseQueryDTO : BaseRequestDTO
	{
		public string? Keyword { get; set; }
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
		public int Skip => (Page - 1) * PageSize;

		[JsonIgnore]
		public bool IsGetAll { get; set; } = false;
		public int Total { get; set; }
	}

	public class BaseQueryDTO<T> : BaseQueryDTO
	{
		public T? Query { get; set; }
	}
}
