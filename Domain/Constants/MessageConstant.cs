namespace Domain.Constants
{
	public static class MessageConstant
	{
		public static class CommonMessage
		{
			public const string UNAUTHORIZED = "Common_401";              // 401 - Chưa xác thực
			public const string ACCESS_DENIED = "Common_403";             // 403 - Không có quyền
			public const string NOT_FOUND = "Common_404";                 // 404 - Không tìm thấy
			public const string INTERNAL_SERVER_ERROR = "Common_500";     // 500 - Lỗi server
			public const string MISSING_PARAM = "Common_501";             // 501 - Thiếu tham số
		}

		public static class ProductCategroyMessage
		{
			public const string NOT_FOUND_PRODUCT_CATEGORY = "Common_1000";                 // Không tìm thấy phân loại sản phẩm
			public const string MISSING_PARAM_MA_MOTA = "Common_1001";                 // Thiếu tham số truyền vào: Mã, Mô tả
			public const string MA_USED = "Common_1002";                 // Mã đã được sử dụng
		}
	}
}
