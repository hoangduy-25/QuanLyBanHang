import React, { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Ticket,
  Search,
  Copy,
  Check,
  Info,
  Calendar,
  X,
} from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { PaginationBar } from '../../components/common/PaginationBar';
import { Voucher } from '../../types/domain';
import { formatVND, formatDate } from '../../utils/formatters';

export const VoucherWalletPage: React.FC = () => {
  const { vouchers } = useApp();
  const navigate = useNavigate();

  const [searchQuery, setSearchQuery] = useState('');
  const [currentPage, setCurrentPage] = useState(1);
  const [copiedCode, setCopiedCode] = useState<string | null>(null);
  const [selectedVoucher, setSelectedVoucher] = useState<Voucher | null>(null);

  const pageSize = 6;

  const now = new Date();

  const getVoucherState = (v: Voucher) => {
    const start = new Date(v.startDate);
    const end = new Date(v.endDate);
    const remaining = Math.max(0, v.usageLimit - v.usedCount);

    if (v.isDeleted || !v.isActive) {
      return { status: 'INACTIVE', label: 'Ngừng áp dụng', canUse: false, remaining };
    }
    if (now < start) {
      return { status: 'UPCOMING', label: 'Sắp diễn ra', canUse: false, remaining };
    }
    if (now > end) {
      return { status: 'EXPIRED', label: 'Đã hết hạn', canUse: false, remaining };
    }
    if (remaining === 0) {
      return { status: 'OUT_OF_QUOTA', label: 'Hết lượt dùng', canUse: false, remaining };
    }
    return { status: 'ACTIVE', label: 'Đang có hiệu lực', canUse: true, remaining };
  };

  // UC-45 (MAJ-07): Khách hàng chỉ xem được các mã giảm giá khả dụng (đang bật, còn hạn, còn lượt, chưa xóa)
  const filteredVouchers = useMemo(() => {
    return vouchers.filter((v) => {
      const state = getVoucherState(v);
      if (!state.canUse) {
        return false;
      }
      if (searchQuery.trim()) {
        const q = searchQuery.toLowerCase().trim();
        return (
          v.code.toLowerCase().includes(q) ||
          v.description.toLowerCase().includes(q)
        );
      }
      return true;
    });
  }, [vouchers, searchQuery]);

  const paginatedVouchers = useMemo(() => {
    const start = (currentPage - 1) * pageSize;
    return filteredVouchers.slice(start, start + pageSize);
  }, [filteredVouchers, currentPage]);

  const handleCopyCode = (code: string) => {
    navigator.clipboard?.writeText(code).catch(() => {});
    setCopiedCode(code);
    setTimeout(() => {
      setCopiedCode((prev) => (prev === code ? null : prev));
    }, 2000);
  };

  const handleUseAtCheckout = (code: string) => {
    handleCopyCode(code);
    navigate(`/checkout?voucher=${encodeURIComponent(code)}`);
  };

  return (
    <div className="space-y-5 pb-16">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-zinc-900 tracking-tight">
          Kho mã giảm giá
        </h1>
        <p className="text-[13px] text-zinc-500 mt-0.5">
          Tra cứu và áp dụng các ưu đãi đang có hiệu lực cho đơn hàng của bạn
        </p>
      </div>

      {/* Standalone Search Pill */}
      <div className="relative max-w-md">
        <Search className="w-4 h-4 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2 pointer-events-none" />
        <input
          type="text"
          maxLength={50}
          value={searchQuery}
          onChange={(e) => {
            setSearchQuery(e.target.value);
            setCurrentPage(1);
          }}
          placeholder="Tìm theo mã code (VD: HCSHOP10) hoặc mô tả ưu đãi..."
          className="w-full h-10 pl-10 pr-8 rounded-full bg-white/80 text-[13px] text-zinc-900 placeholder:text-zinc-400 focus:outline-none focus:ring-2 focus:ring-zinc-900/10 focus:bg-white border border-zinc-200/80 focus:border-zinc-300 transition-all"
        />
        {searchQuery && (
          <button
            type="button"
            onClick={() => {
              setSearchQuery('');
              setCurrentPage(1);
            }}
            className="absolute right-3 top-1/2 -translate-y-1/2 text-zinc-400 hover:text-zinc-700"
          >
            <X className="w-3.5 h-3.5" />
          </button>
        )}
      </div>

      {/* Voucher Grid */}
      {filteredVouchers.length === 0 ? (
        <div className="bg-white rounded-3xl border border-zinc-200/70 p-12 text-center max-w-md mx-auto">
          <div className="w-12 h-12 rounded-2xl bg-zinc-100 text-zinc-400 flex items-center justify-center mx-auto mb-3">
            <Ticket className="w-6 h-6" />
          </div>
          <h2 className="text-[15px] font-semibold text-zinc-900">
            Không tìm thấy mã giảm giá phù hợp
          </h2>
          <p className="text-[13px] text-zinc-500 mt-1">
            Thử đổi từ khóa tìm kiếm hoặc quay lại sau để săn ưu đãi mới từ HCShop.
          </p>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {paginatedVouchers.map((voucher) => {
              const state = getVoucherState(voucher);
              const usagePercent = Math.min(
                100,
                Math.round((voucher.usedCount / voucher.usageLimit) * 100)
              );

              const conditionSummary =
                voucher.discountType === 'PhanTram' && voucher.maxDiscountAmount
                  ? `tối đa ${formatVND(voucher.maxDiscountAmount)}${
                      voucher.minOrderValue > 0
                        ? ` cho đơn từ ${formatVND(voucher.minOrderValue)}`
                        : ''
                    }`
                  : voucher.minOrderValue > 0
                  ? `cho đơn từ ${formatVND(voucher.minOrderValue)}`
                  : voucher.description;

              return (
                <div
                  key={voucher.id}
                  className="rounded-[22px] border border-[#f5d5cb] bg-gradient-to-b from-[#fce0d7] via-[#fef5f2] to-white p-5 flex flex-col justify-between transition-all hover:border-[#eba995] hover:shadow-sm"
                >
                  <div>
                    {/* Discount headline */}
                    <h3 className="text-lg font-bold text-zinc-900 leading-snug">
                      {voucher.discountType === 'PhanTram'
                        ? `Giảm ${voucher.discountValue}%`
                        : `Giảm ${formatVND(voucher.discountValue)}`}
                    </h3>
                    <p className="text-[13px] text-zinc-600 mt-0.5">
                      {conditionSummary}
                    </p>

                    {/* Remaining usage + progress bar */}
                    <div className="mt-5 text-[12px] text-zinc-500">
                      Còn lại:{' '}
                      <span className="font-semibold text-zinc-900">
                        {state.remaining}/{voucher.usageLimit} lượt
                      </span>
                    </div>
                    <div className="w-full h-1.5 bg-zinc-100 rounded-full overflow-hidden mt-2">
                      <div
                        className={`h-full rounded-full bg-[#EE4D2D] ${
                          voucher.usedCount > 0 ? 'min-w-[8px]' : ''
                        }`}
                        style={{ width: `${usagePercent}%` }}
                      />
                    </div>
                  </div>

                  {/* Footer Actions */}
                  <div className="mt-5 flex items-center justify-between gap-2">
                    <div className="flex items-center gap-1.5 text-[11px] text-zinc-400">
                      <Calendar className="w-3.5 h-3.5" />
                      <span>HSD: {formatDate(voucher.endDate)}</span>
                    </div>

                    <div className="flex items-center gap-2">
                      <button
                        type="button"
                        onClick={() => setSelectedVoucher(voucher)}
                        className="inline-flex items-center gap-1 px-3 py-1.5 rounded-full text-[12px] font-medium bg-white border border-zinc-200/80 text-zinc-700 hover:bg-zinc-50 transition-colors"
                      >
                        <Info className="w-3.5 h-3.5" />
                        Chi tiết
                      </button>

                      <button
                        type="button"
                        disabled={!state.canUse}
                        onClick={() => handleCopyCode(voucher.code)}
                        className={`inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-full text-[12px] font-medium transition-colors ${
                          !state.canUse
                            ? 'bg-zinc-100 text-zinc-400 cursor-not-allowed'
                            : copiedCode === voucher.code
                            ? 'bg-emerald-600 text-white border border-emerald-600'
                            : 'bg-white border border-[#dc6b4a] text-[#c85535] hover:bg-[#fff5f2]'
                        }`}
                      >
                        {copiedCode === voucher.code ? (
                          <>
                            <Check className="w-3.5 h-3.5" />
                            Đã chép
                          </>
                        ) : (
                          <>
                            <Copy className="w-3.5 h-3.5" />
                            Sao chép
                          </>
                        )}
                      </button>
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
          <PaginationBar
            currentPage={currentPage}
            totalItems={filteredVouchers.length}
            pageSize={pageSize}
            onPageChange={setCurrentPage}
            itemLabel="mã giảm giá"
          />
        </>
      )}

      {/* Detail Modal (UC-47: Xem chi tiết mã giảm giá) */}
      {selectedVoucher && (
        <div className="fixed inset-0 z-50 bg-black/40 backdrop-blur-[2px] flex items-center justify-center p-4">
          <div className="bg-white rounded-3xl border border-zinc-200/80 max-w-md w-full p-6 shadow-xl space-y-4 animate-in fade-in zoom-in-95 duration-150">
            <div className="flex items-start justify-between gap-3">
              <div>
                <span className="text-[11px] font-semibold uppercase tracking-wider text-zinc-400">
                  Chi tiết mã giảm giá
                </span>
                <div className="flex items-center gap-2 mt-1">
                  <span className="text-xl font-bold font-mono text-zinc-900">
                    {selectedVoucher.code}
                  </span>
                  <span className="px-2.5 py-0.5 rounded-full text-[11px] font-medium bg-zinc-100 text-zinc-700">
                    {getVoucherState(selectedVoucher).label}
                  </span>
                </div>
              </div>

              <button
                type="button"
                onClick={() => setSelectedVoucher(null)}
                className="w-8 h-8 rounded-full bg-zinc-100 text-zinc-500 hover:text-zinc-900 flex items-center justify-center"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            <p className="text-[13px] text-zinc-600 bg-[#f8f9fa] p-3.5 rounded-2xl border border-zinc-200/60">
              {selectedVoucher.description}
            </p>

            {/* 5 Validation Conditions Breakdown */}
            <div className="space-y-2.5 text-[13px]">
              <div className="font-semibold text-zinc-900 text-[12px] uppercase tracking-wider">
                Điều kiện áp dụng
              </div>

              <div className="flex items-center justify-between py-1.5 border-b border-zinc-100">
                <span className="text-zinc-500">1. Loại giảm giá</span>
                <span className="font-semibold text-zinc-900">
                  {selectedVoucher.discountType === 'PhanTram'
                    ? `Theo phần trăm (${selectedVoucher.discountValue}%)`
                    : `Số tiền cố định (${formatVND(selectedVoucher.discountValue)})`}
                </span>
              </div>

              {selectedVoucher.maxDiscountAmount && (
                <div className="flex items-center justify-between py-1.5 border-b border-zinc-100">
                  <span className="text-zinc-500">2. Mức giảm tối đa</span>
                  <span className="font-semibold text-zinc-900">
                    {formatVND(selectedVoucher.maxDiscountAmount)}
                  </span>
                </div>
              )}

              <div className="flex items-center justify-between py-1.5 border-b border-zinc-100">
                <span className="text-zinc-500">3. Giá trị đơn hàng tối thiểu</span>
                <span className="font-semibold text-zinc-900">
                  {formatVND(selectedVoucher.minOrderValue)}
                </span>
              </div>

              <div className="flex items-center justify-between py-1.5 border-b border-zinc-100">
                <span className="text-zinc-500">4. Thời gian hiệu lực</span>
                <span className="font-semibold text-zinc-900">
                  {formatDate(selectedVoucher.startDate)} → {formatDate(selectedVoucher.endDate)}
                </span>
              </div>

              <div className="flex items-center justify-between py-1.5">
                <span className="text-zinc-500">5. Lượt sử dụng khả dụng</span>
                <span className="font-semibold text-zinc-900">
                  Đã dùng {selectedVoucher.usedCount} / {selectedVoucher.usageLimit} lượt
                </span>
              </div>
            </div>

            <div className="pt-2 flex items-center gap-2.5">
              <button
                type="button"
                onClick={() => handleCopyCode(selectedVoucher.code)}
                className="flex-1 py-2.5 rounded-full border border-zinc-200 text-[13px] font-semibold text-zinc-800 hover:bg-zinc-50 transition-colors"
              >
                Sao chép mã
              </button>
              {getVoucherState(selectedVoucher).canUse && (
                <button
                  type="button"
                  onClick={() => handleUseAtCheckout(selectedVoucher.code)}
                  className="flex-1 py-2.5 rounded-full bg-zinc-900 text-white text-[13px] font-semibold hover:bg-zinc-800 transition-colors"
                >
                  Dùng ngay ở Thanh toán
                </button>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
