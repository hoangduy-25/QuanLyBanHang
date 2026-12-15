import React, { useEffect, useRef, useState } from 'react';
import { Navigate, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import {
  BarChart3,
  Boxes,
  ClipboardList,
  LogOut,
  MessageSquare,
  Package,
  ShieldCheck,
  Store,
  TicketPercent,
  Users,
} from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { LoadingSpinner } from '../common/StateFeedback';

export const PortalLayout: React.FC = () => {
  const {
    isBootstrapping,
    currentUser,
    hasPermission,
    orders,
    products,
    reviews,
    logoutUser,
  } = useApp();
  const navigate = useNavigate();
  const location = useLocation();
  const [menuOpen, setMenuOpen] = useState(false);
  const menuRef = useRef<HTMLDivElement>(null);

  const pendingOrdersCount = orders.filter((o) => o.status === 'ChoXacNhan').length;
  const lowStockCount = products.filter(
    (p) => !p.isDeleted && p.stock <= p.minStockThreshold
  ).length;
  const unansweredReviewsCount = reviews.filter((r) => !r.storeReply).length;

  const isStaffOrAdmin =
    currentUser?.role === 'NhanVien' || currentUser?.role === 'QuanLy';

  const navItems: {
    to: string;
    end?: boolean;
    label: string;
    icon: React.ComponentType<{ className?: string }>;
    badge?: string;
    isNew?: boolean;
    requiredPermissions: string[];
  }[] = [
    {
      to: '/portal',
      end: true,
      label: 'Tổng quan',
      icon: BarChart3,
      requiredPermissions: ['reports.view'],
    },
    {
      to: '/portal/orders',
      label: 'Đơn hàng',
      icon: ClipboardList,
      badge: pendingOrdersCount > 0 ? String(pendingOrdersCount) : undefined,
      requiredPermissions: ['orders.view'],
    },
    {
      to: '/portal/inventory',
      label: 'Kho hàng',
      icon: Boxes,
      badge: lowStockCount > 0 ? String(lowStockCount) : undefined,
      requiredPermissions: ['inventory.view'],
    },
    {
      to: '/portal/products',
      label: 'Sản phẩm',
      icon: Package,
      requiredPermissions: ['products.create', 'products.edit', 'products.visibility', 'categories.manage'],
    },
    {
      to: '/portal/vouchers',
      label: 'Khuyến mãi',
      icon: TicketPercent,
      requiredPermissions: ['vouchers.create', 'vouchers.edit'],
    },
    {
      to: '/portal/reviews',
      label: 'Đánh giá',
      icon: MessageSquare,
      badge: unansweredReviewsCount > 0 ? String(unansweredReviewsCount) : undefined,
      requiredPermissions: ['reviews.reply'],
    },
    {
      to: '/portal/accounts',
      label: 'Tài khoản',
      icon: Users,
      requiredPermissions: ['accounts.view'],
    },
    {
      to: '/portal/rbac',
      label: 'Phân quyền',
      icon: ShieldCheck,
      requiredPermissions: ['rbac.manage'],
    },
  ];

  // Redirect nếu vai trò/quyền hiện tại không được phép truy cập route portal đang mở
  useEffect(() => {
    if (!isStaffOrAdmin) return;
    const path = location.pathname.replace(/\/+$/, '');
    const allowedPaths = navItems
      .filter((item) => item.requiredPermissions.some((p) => hasPermission(p)))
      .map((item) => item.to);
    if (allowedPaths.length > 0 && !allowedPaths.includes(path)) {
      navigate(allowedPaths[0], { replace: true });
    }
  }, [isStaffOrAdmin, location.pathname, hasPermission, navigate]);

  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(e.target as Node)) {
        setMenuOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  if (isBootstrapping) {
    return (
      <div className="min-h-screen flex items-center justify-center p-6 hc-ambient-bg">
        <LoadingSpinner message="Đang xác thực phiên làm việc..." />
      </div>
    );
  }

  if (!isStaffOrAdmin) {
    return <Navigate to={currentUser ? '/' : '/auth'} replace />;
  }

  return (
    <div className="min-h-screen flex hc-ambient-bg text-zinc-900">
      {/* Frosted Left Sidebar */}
      <aside className="no-print w-56 shrink-0 sticky top-0 h-screen flex flex-col justify-between p-4 select-none border-r border-white/75 bg-white/45">
        <div className="space-y-6">
          {/* Top-Left User Profile Trigger */}
          <div className="relative" ref={menuRef}>
            <button
              onClick={() => setMenuOpen((prev) => !prev)}
              className="w-full flex items-center gap-3 px-2 py-1.5 rounded-xl hover:bg-zinc-200/50 transition-colors text-left focus:outline-none"
            >
              {currentUser.avatar ? (
                <img
                  src={currentUser.avatar}
                  alt={currentUser.fullName}
                  className="w-9 h-9 rounded-full object-cover border border-zinc-200 shrink-0"
                />
              ) : (
                <div className="w-9 h-9 rounded-full bg-gradient-to-tr from-sky-200 via-indigo-300 to-purple-300 shrink-0" />
              )}
              <div className="min-w-0 flex-1 leading-tight">
                <p className="text-xs font-semibold text-zinc-900 truncate">
                  {currentUser.fullName}
                </p>
                <p className="text-[11px] text-zinc-400 truncate mt-0.5">
                  {currentUser.email}
                </p>
              </div>
            </button>

            {menuOpen && (
              <div className="absolute left-0 mt-2 w-60 rounded-2xl bg-white border border-zinc-200/80 shadow-xl py-2 z-50 text-xs">
                <button
                  onClick={() => {
                    setMenuOpen(false);
                    navigate('/');
                  }}
                  className="w-full flex items-center gap-2.5 px-3.5 py-2 hover:bg-zinc-100 text-zinc-700 text-left"
                >
                  <Store className="w-4 h-4 text-zinc-400" />
                  <span>Trang bán hàng</span>
                </button>
                <div className="my-1.5 border-t border-zinc-100" />
                <button
                  onClick={() => {
                    setMenuOpen(false);
                    logoutUser();
                    navigate('/auth');
                  }}
                  className="w-full flex items-center gap-2.5 px-3.5 py-2 hover:bg-rose-50 text-rose-600 text-left"
                >
                  <LogOut className="w-4 h-4" />
                  <span>Đăng xuất</span>
                </button>
              </div>
            )}
          </div>

          {/* Navigation Links */}
          <nav className="space-y-1">
            {navItems
              .filter((item) => item.requiredPermissions.some((p) => hasPermission(p)))
              .map((item) => {
                const Icon = item.icon;
                return (
                  <NavLink
                    key={item.to}
                    to={item.to}
                    end={item.end}
                    className={({ isActive }) =>
                      `flex items-center justify-between px-3.5 py-2.5 rounded-full text-xs transition-all ${
                        isActive
                          ? 'bg-white/95 text-[#0055a5] font-semibold border border-white shadow-[0_6px_18px_-4px_rgba(0,85,165,0.16),inset_0_1px_0_rgba(255,255,255,1)]'
                          : 'text-zinc-600 hover:bg-white/55 hover:text-zinc-900 font-medium border border-transparent'
                      }`
                    }
                  >
                    {({ isActive }) => (
                      <>
                        <div className="flex items-center gap-3">
                          <Icon
                            className={`w-4 h-4 stroke-[1.75] ${
                              isActive ? 'text-[#0055a5]' : 'text-zinc-500'
                            }`}
                          />
                          <span>{item.label}</span>
                        </div>
                        {item.isNew ? (
                          <span className="text-[10px] font-medium px-2 py-0.5 rounded-full bg-emerald-100/80 text-emerald-700">
                            New
                          </span>
                        ) : item.badge ? (
                          <span
                            className={`text-[11px] font-semibold ${
                              isActive ? 'text-[#0055a5]' : 'text-zinc-500'
                            }`}
                          >
                            {item.badge}
                          </span>
                        ) : null}
                      </>
                    )}
                  </NavLink>
                );
              })}
          </nav>
        </div>

        {/* Bottom Links */}
        <div className="space-y-1 pt-4">
          <button
            onClick={() => navigate('/')}
            className="w-full flex items-center gap-3 px-3.5 py-2 rounded-full text-xs font-medium text-zinc-600 hover:bg-zinc-200/40 hover:text-zinc-900 transition-colors"
          >
            <Store className="w-4 h-4 text-zinc-500 stroke-[1.75]" />
            <span>Trang bán hàng</span>
          </button>
          <button
            onClick={() => {
              logoutUser();
              navigate('/auth');
            }}
            className="w-full flex items-center gap-3 px-3.5 py-2 rounded-full text-xs font-medium text-zinc-600 hover:bg-zinc-200/40 hover:text-zinc-900 transition-colors"
          >
            <LogOut className="w-4 h-4 text-zinc-500 stroke-[1.75]" />
            <span>Đăng xuất</span>
          </button>
        </div>
      </aside>

      {/* Main Content Area */}
      <main className="flex-1 p-6 lg:p-8 overflow-y-auto max-w-6xl">
        <Outlet />
      </main>
    </div>
  );
};
