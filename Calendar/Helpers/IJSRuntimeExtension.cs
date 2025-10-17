using Microsoft.JSInterop;

namespace Calendar.Helpers
{
    public static class IJSRuntimeExtension
    {
        public static async ValueTask ToastrSuccess(this IJSRuntime JSRuntime, string message, string title = "Success")
        {
            await JSRuntime.InvokeVoidAsync("toastr.success", message, title);
        }

        public static async ValueTask ToastrInfo(this IJSRuntime JSRuntime, string message, string title = "Info")
        {
            await JSRuntime.InvokeVoidAsync("toastr.info", message, title);
        }
    }
}
