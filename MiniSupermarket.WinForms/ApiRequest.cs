namespace MiniSupermarket.WinForms
{
    internal static class ApiRequest
    {
        internal static async Task<HttpResponseMessage?> SendAsync(
            IWin32Window owner, Func<Task<HttpResponseMessage>> send)
        {
            try
            {
                return await send();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(owner, "Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show(owner, "Yêu cầu đến Server đã hết thời gian chờ.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }
    }
}
