import React, { useCallback, useEffect, useMemo, useState } from 'react';
import {
  AlertCircle,
  AlertTriangle,
  CheckCircle2,
  KeyRound,
  RefreshCw,
  RotateCcw,
  Save,
  Search,
  ShieldCheck,
  X,
} from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { LoadingSpinner } from '../../components/common/StateFeedback';
import { PermissionItemDto, RoleWithPermissionsDto } from '../../services/backendDtos';
import { rbacApi } from '../../services/hcshopApi';
import { ROLE_LABELS } from '../../utils/formatters';

const RESOURCE_GROUP_LABELS: Record<string, string> = {
  auth: 'Xác thực & Phiên',
  profile: 'Hồ sơ cá nhân',
  upload: 'Tải lên hình ảnh',
  accounts: 'Quản lý tài khoản',
  addresses: 'Sổ địa chỉ',
  categories: 'Danh mục sản phẩm',
  products: 'Sản phẩm',
  inventory: 'Kho hàng',
  cart: 'Giỏ hàng',
  wishlist: 'Yêu thích',
  checkout: 'Đặt hàng & Thanh toán',
  orders: 'Đơn hàng',
  vouchers: 'Mã giảm giá',
  reviews: 'Đánh giá & Phản hồi',
  reports: 'Báo cáo thống kê',
  rbac: 'Quản trị RBAC',
};

function getResourceGroup(code: string): string {
  const prefix = code.split('.')[0]?.toLowerCase() || 'other';
  return prefix;
}

export const RbacManagementPage: React.FC = () => {
  const { currentUser, currentPermissions, hasPermission, refreshMyPermissions } = useApp();

  const [roles, setRoles] = useState<RoleWithPermissionsDto[]>([]);
  const [permissions, setPermissions] = useState<PermissionItemDto[]>([]);
  const [selectedRoleId, setSelectedRoleId] = useState<number | null>(null);
  const [draftPermissions, setDraftPermissions] = useState<string[]>([]);
  const [searchQuery, setSearchQuery] = useState('');
  const [groupFilter, setGroupFilter] = useState<string>('ALL');

  const [isLoading, setIsLoading] = useState(true);
  const [isSaving, setIsSaving] = useState(false);
  const [feedback, setFeedback] = useState<{ ok: boolean; text: string } | null>(null);

  const loadRbacMatrix = useCallback(async () => {
    setIsLoading(true);
    try {
      const [rolesRes, permsRes] = await Promise.all([
        rbacApi.getRoles(),
        rbacApi.getPermissions(),
      ]);

      if (!rolesRes.ok || !rolesRes.data) {
        setFeedback({ ok: false, text: rolesRes.message || 'Không tải được danh sách vai trò.' });
        return;
      }
      if (!permsRes.ok || !permsRes.data) {
        setFeedback({
          ok: false,
          text: permsRes.message || 'Không tải được danh mục quyền hạn.',
        });
        return;
      }

      setRoles(rolesRes.data);
      setPermissions(permsRes.data);

      setSelectedRoleId((prev) => {
        const nextId =
          prev && rolesRes.data!.some((r) => r.id === prev)
            ? prev
            : rolesRes.data![0]?.id ?? null;
        const target = rolesRes.data!.find((r) => r.id === nextId);
        if (target) {
          setDraftPermissions([...target.permissions]);
        }
        return nextId;
      });
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadRbacMatrix();
  }, [loadRbacMatrix]);

  const activeRole = useMemo(
    () => roles.find((r) => r.id === selectedRoleId) || null,
    [roles, selectedRoleId]
  );

  const handleSelectRole = (role: RoleWithPermissionsDto) => {
    setSelectedRoleId(role.id);
    setDraftPermissions([...role.permissions]);
    setFeedback(null);
  };

  const hasUnsavedChanges = useMemo(() => {
    if (!activeRole) return false;
    const a = [...activeRole.permissions].sort().join('|');
    const b = [...draftPermissions].sort().join('|');
    return a !== b;
  }, [activeRole, draftPermissions]);

  const resourceGroups = useMemo(() => {
    const groups = new Set<string>();
    permissions.forEach((p) => groups.add(getResourceGroup(p.code)));
    return Array.from(groups);
  }, [permissions]);

  const filteredPermissions = useMemo(() => {
    const q = searchQuery.trim().toLowerCase();
    return permissions.filter((p) => {
      if (groupFilter !== 'ALL' && getResourceGroup(p.code) !== groupFilter) {
        return false;
      }
      if (q) {
        return (
          p.code.toLowerCase().includes(q) ||
          (p.description || '').toLowerCase().includes(q)
        );
      }
      return true;
    });
  }, [permissions, groupFilter, searchQuery]);

  const groupedPermissions = useMemo(() => {
    const map = new Map<string, PermissionItemDto[]>();
    filteredPermissions.forEach((p) => {
      const grp = getResourceGroup(p.code);
      const list = map.get(grp) || [];
      list.push(p);
      map.set(grp, list);
    });
    return Array.from(map.entries());
  }, [filteredPermissions]);

  const togglePermission = (code: string) => {
    setDraftPermissions((prev) =>
      prev.includes(code) ? prev.filter((item) => item !== code) : [...prev, code]
    );
  };

  const toggleGroupSelection = (groupItems: PermissionItemDto[]) => {
    const codes = groupItems.map((i) => i.code);
    const allSelected = codes.every((c) => draftPermissions.includes(c));
    if (allSelected) {
      setDraftPermissions((prev) => prev.filter((c) => !codes.includes(c)));
    } else {
      setDraftPermissions((prev) => Array.from(new Set([...prev, ...codes])));
    }
  };

  const handleSave = async () => {
    if (!activeRole || isSaving) return;
    setIsSaving(true);
    setFeedback(null);
    try {
      const res = await rbacApi.updateRolePermissions(activeRole.id, draftPermissions);
      if (!res.ok || !res.data) {
        setFeedback({ ok: false, text: res.message || 'Cập nhật phân quyền thất bại.' });
        return;
      }

      setRoles((prev) =>
        prev.map((r) => (r.id === res.data!.id ? res.data! : r))
      );
      setDraftPermissions([...res.data.permissions]);
      await refreshMyPermissions();
      setFeedback({
        ok: true,
        text: `Đã cập nhật ${res.data.permissions.length} quyền cho vai trò "${ROLE_LABELS[res.data.name as keyof typeof ROLE_LABELS] || res.data.name}" thành công.`,
      });
    } finally {
      setIsSaving(false);
    }
  };

  const isRemovingSelfRbac =
    activeRole?.name === 'QuanLy' && !draftPermissions.includes('rbac.manage');

  if (!hasPermission('rbac.manage') && currentUser?.role !== 'QuanLy') {
    return (
      <div className="bg-white rounded-2xl border border-zinc-200/80 p-8 text-center space-y-2">
        <ShieldCheck className="w-8 h-8 text-rose-500 mx-auto" />
        <h2 className="text-sm font-bold text-zinc-900">Không có quyền truy cập</h2>
        <p className="text-xs text-zinc-500">
          Chức năng quản trị RBAC yêu cầu quyền <code>rbac.manage</code>.
        </p>
      </div>
    );
  }

  if (isLoading) {
    return (
      <div className="py-16">
        <LoadingSpinner message="Đang tải ma trận vai trò và quyền hạn RBAC..." />
      </div>
    );
  }

  return (
    <div className="space-y-6 pb-12">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-zinc-900 tracking-tight">
            Phân quyền động (RBAC)
          </h1>
          <p className="text-xs text-zinc-500 mt-0.5">
            Quản lý ma trận vai trò và mã quyền theo chuẩn <code>tainguyen.hanhdong</code> trong CSDL
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2 text-xs">
          <span className="px-3 py-1.5 rounded-full bg-white border border-zinc-200/80 text-zinc-700 font-medium">
            Vai trò: <strong>{roles.length}</strong>
          </span>
          <span className="px-3 py-1.5 rounded-full bg-white border border-zinc-200/80 text-zinc-700 font-medium">
            Tổng quyền: <strong>{permissions.length}</strong>
          </span>
          <button
            type="button"
            onClick={() => void loadRbacMatrix()}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full bg-zinc-100 hover:bg-zinc-200/80 text-zinc-700 font-medium transition-colors"
          >
            <RefreshCw className="w-3.5 h-3.5" />
            <span>Tải lại</span>
          </button>
        </div>
      </div>

      {/* Feedback Banner */}
      {feedback && (
        <div
          className={`p-3.5 rounded-2xl border text-xs flex items-center justify-between gap-3 ${
            feedback.ok
              ? 'bg-emerald-50 border-emerald-200 text-emerald-800'
              : 'bg-rose-50 border-rose-200 text-rose-800'
          }`}
        >
          <div className="flex items-center gap-2">
            {feedback.ok ? (
              <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
            ) : (
              <AlertCircle className="w-4 h-4 text-rose-600 shrink-0" />
            )}
            <span>{feedback.text}</span>
          </div>
          <button
            type="button"
            onClick={() => setFeedback(null)}
            className="text-zinc-400 hover:text-zinc-700"
          >
            <X className="w-4 h-4" />
          </button>
        </div>
      )}

      {/* Role Selector Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {roles.map((role) => {
          const isActive = role.id === activeRole?.id;
          const displayName =
            ROLE_LABELS[role.name as keyof typeof ROLE_LABELS] || role.name;
          return (
            <button
              key={role.id}
              type="button"
              onClick={() => handleSelectRole(role)}
              className={`text-left p-4 rounded-2xl border transition-all ${
                isActive
                  ? 'bg-zinc-900 border-zinc-900 text-white shadow-sm'
                  : 'bg-white border-zinc-200/80 text-zinc-900 hover:border-zinc-300'
              }`}
            >
              <div className="flex items-center justify-between gap-2">
                <div className="flex items-center gap-2">
                  <ShieldCheck
                    className={`w-4 h-4 ${isActive ? 'text-emerald-400' : 'text-zinc-500'}`}
                  />
                  <span className="text-sm font-bold">{displayName}</span>
                </div>
                <span
                  className={`px-2.5 py-0.5 rounded-full text-[11px] font-semibold ${
                    isActive
                      ? 'bg-white/15 text-white'
                      : 'bg-zinc-100 text-zinc-600'
                  }`}
                >
                  {isActive ? draftPermissions.length : role.permissions.length} / {permissions.length}
                </span>
              </div>
              <p
                className={`text-xs mt-1.5 line-clamp-2 ${
                  isActive ? 'text-zinc-300' : 'text-zinc-500'
                }`}
              >
                {role.description || `Mã vai trò: ${role.name}`}
              </p>
            </button>
          );
        })}
      </div>

      {/* Warning if removing rbac.manage from QuanLy */}
      {isRemovingSelfRbac && (
        <div className="p-3.5 rounded-2xl bg-amber-50 border border-amber-200 text-amber-800 text-xs flex items-start gap-2.5">
          <AlertTriangle className="w-4 h-4 text-amber-600 shrink-0 mt-0.5" />
          <div>
            <strong>Cảnh báo:</strong> Bạn đang bỏ quyền <code>rbac.manage</code> khỏi vai trò{' '}
            <strong>Quản lý</strong>. Sau khi lưu, tài khoản Quản lý sẽ không thể truy cập API quản trị phân quyền này nữa cho tới khi cấp lại trong CSDL.
          </div>
        </div>
      )}

      {/* Action & Filter Bar */}
      {activeRole && (
        <div className="bg-white rounded-2xl border border-zinc-200/80 p-4 space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-3">
            <div className="flex flex-wrap items-center gap-2.5 flex-1">
              <div className="relative w-full sm:w-64">
                <Search className="w-3.5 h-3.5 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2" />
                <input
                  type="text"
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                  placeholder="Tìm mã quyền hoặc mô tả..."
                  className="w-full h-9 pl-9 pr-3.5 rounded-full bg-[#f4f4f5] text-xs text-zinc-900 placeholder:text-zinc-400 focus:outline-none focus:ring-1 focus:ring-zinc-300"
                />
              </div>

              <select
                value={groupFilter}
                onChange={(e) => setGroupFilter(e.target.value)}
                aria-label="Lọc nhóm tài nguyên"
                className="h-9 px-3 rounded-full bg-[#f4f4f5] text-xs font-medium text-zinc-700 focus:outline-none"
              >
                <option value="ALL">Tất cả nhóm ({permissions.length})</option>
                {resourceGroups.map((grp) => (
                  <option key={grp} value={grp}>
                    {RESOURCE_GROUP_LABELS[grp] || grp}
                  </option>
                ))}
              </select>
            </div>

            <div className="flex items-center gap-2">
              {hasUnsavedChanges && (
                <span className="text-[11px] font-medium text-amber-600 bg-amber-50 px-2.5 py-1 rounded-full">
                  Có thay đổi chưa lưu
                </span>
              )}
              <button
                type="button"
                disabled={!hasUnsavedChanges || isSaving}
                onClick={() => setDraftPermissions([...activeRole.permissions])}
                className="h-9 px-3.5 rounded-full border border-zinc-200 text-xs font-medium text-zinc-700 hover:bg-zinc-50 disabled:opacity-40 inline-flex items-center gap-1.5"
              >
                <RotateCcw className="w-3.5 h-3.5" />
                <span>Hoàn tác</span>
              </button>
              <button
                type="button"
                disabled={!hasUnsavedChanges || isSaving}
                onClick={() => void handleSave()}
                className="h-9 px-4 rounded-full bg-zinc-900 hover:bg-zinc-800 text-xs font-semibold text-white disabled:opacity-40 inline-flex items-center gap-1.5 transition-colors"
              >
                <Save className="w-3.5 h-3.5" />
                <span>{isSaving ? 'Đang lưu...' : 'Lưu phân quyền'}</span>
              </button>
            </div>
          </div>

          {/* Grouped Permission Checkboxes */}
          {groupedPermissions.length === 0 ? (
            <div className="py-10 text-center text-xs text-zinc-400">
              Không tìm thấy quyền nào khớp bộ lọc.
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {groupedPermissions.map(([groupKey, items]) => {
                const selectedInGroup = items.filter((i) =>
                  draftPermissions.includes(i.code)
                ).length;
                const allSelected = selectedInGroup === items.length;
                return (
                  <div
                    key={groupKey}
                    className="rounded-2xl border border-zinc-200/70 bg-[#fafafa] p-3.5 space-y-2.5"
                  >
                    <div className="flex items-center justify-between gap-2 pb-2 border-b border-zinc-200/60">
                      <div>
                        <h3 className="text-xs font-bold text-zinc-900">
                          {RESOURCE_GROUP_LABELS[groupKey] || groupKey}
                        </h3>
                        <p className="text-[11px] text-zinc-400">
                          {selectedInGroup} / {items.length} quyền được bật
                        </p>
                      </div>
                      <button
                        type="button"
                        onClick={() => toggleGroupSelection(items)}
                        className="text-[11px] font-semibold px-2.5 py-1 rounded-full bg-white border border-zinc-200 text-zinc-700 hover:bg-zinc-100"
                      >
                        {allSelected ? 'Bỏ chọn nhóm' : 'Chọn cả nhóm'}
                      </button>
                    </div>

                    <div className="space-y-1.5">
                      {items.map((perm) => {
                        const checked = draftPermissions.includes(perm.code);
                        return (
                          <label
                            key={perm.code}
                            className={`flex items-start gap-2.5 p-2 rounded-xl cursor-pointer transition-colors ${
                              checked
                                ? 'bg-white border border-zinc-200/80 shadow-[0_1px_2px_rgba(0,0,0,0.03)]'
                                : 'hover:bg-white/60 border border-transparent'
                            }`}
                          >
                            <input
                              type="checkbox"
                              checked={checked}
                              onChange={() => togglePermission(perm.code)}
                              className="mt-0.5 rounded border-zinc-300 text-zinc-900 focus:ring-zinc-900"
                            />
                            <div className="min-w-0 flex-1">
                              <div className="text-xs font-mono font-semibold text-zinc-800">
                                {perm.code}
                              </div>
                              {perm.description && perm.description !== perm.code && (
                                <div className="text-[11px] text-zinc-500 mt-0.5">
                                  {perm.description}
                                </div>
                              )}
                            </div>
                          </label>
                        );
                      })}
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      )}

      {/* Current Token Permissions Preview (/api/phan-quyen/toi) */}
      <div className="bg-white rounded-2xl border border-zinc-200/80 p-4 space-y-2.5">
        <div className="flex items-center justify-between gap-2">
          <div className="flex items-center gap-2">
            <KeyRound className="w-4 h-4 text-zinc-500" />
            <h2 className="text-xs font-bold text-zinc-900">
              Quyền hiệu lực của phiên hiện tại (<code>GET /api/phan-quyen/toi</code>)
            </h2>
          </div>
          <span className="text-[11px] text-zinc-500">
            {currentPermissions.length} quyền đang kích hoạt
          </span>
        </div>
        <div className="flex flex-wrap gap-1.5">
          {currentPermissions.map((code) => (
            <span
              key={code}
              className="px-2.5 py-0.5 rounded-full bg-zinc-100 text-zinc-700 font-mono text-[11px]"
            >
              {code}
            </span>
          ))}
        </div>
      </div>
    </div>
  );
};
