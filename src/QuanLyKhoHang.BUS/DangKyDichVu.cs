using Microsoft.Extensions.DependencyInjection;
using QuanLyKhoHang.DAL;

namespace QuanLyKhoHang.BUS;

public static class DangKyDichVu
{
    // GUI chỉ cần biết các interface BUS. DAO dùng chung factory, mỗi thao tác có context riêng.
    public static IServiceCollection AddQuanLyKho(this IServiceCollection services)
    {
        services.AddSingleton(_ => AppDbContextFactory.FromEnvironment());
        services.AddTransient<ISanPhamDAO, SanPhamDAO>();
        services.AddTransient<ISanPhamBUS, SanPhamBUS>();
        services.AddTransient<INhapKhoDAO, NhapKhoDAO>();
        services.AddTransient<INhapKhoBUS, NhapKhoBUS>();
        services.AddTransient<IXuatKhoDAO, XuatKhoDAO>();
        services.AddTransient<IXuatKhoBUS, XuatKhoBUS>();
        services.AddTransient<ThongKeDAO>();
        services.AddTransient<IThongKeBUS, ThongKeBUS>();
        return services;
    }
}
