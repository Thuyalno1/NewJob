namespace Application.DTOs.Common
{
	/// <summary>
	/// Model nhận request từ client
	/// </summary>
	public class BaseQueryDTO
	{
		public string? Keyword { get; set; }
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
	}

	public class BaseQueryDTO<T> : BaseQueryDTO
	{
		public T? Query { get; set; }
	}

	/// <summary>
	/// Model được convert từ BaseQueryDTO và làm đầu vào cho service
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public class QueryDTO : BaseRequestDTO
	{
		public string? Keyword { get; set; }
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
		public int Skip => (Page - 1) * PageSize;
		public bool IsGetAll { get; set; } = false;
		public int Total { get; set; }
	}

	public class QueryDTO<T> : QueryDTO
	{
		public T? Query { get; set; }
	}
}
