import React, { useEffect, useState, useMemo } from 'react';
import { Link, Navigate } from 'react-router-dom';
import {
  Package,
  Search,
  CheckCircle2,
  XCircle,
  AlertCircle,
  ChevronRight,
  Star,
  MapPin,
  CreditCard,
  X,
} from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { ImageUploadField } from '../../components/common/ImageUploadField';
import { PaginationBar } from '../../components/common/PaginationBar';
import { Order, OrderStatus } from '../../types/domain';
import { formatVND, formatDateTime, ORDER_STATUS_META, PAYMENT_METHOD_LABELS } from '../../utils/formatters';

const STATUS_TABS: { id: 'ALL' | OrderStatus; label: string }[] = [
  { id: 'ALL', label: 'Tất cả' },
  { id: 'ChoXacNhan', label: 'Chờ xác nhận' },
  { id: 'DaXacNhan', label: 'Đã xác nhận' },
  { id: 'DangChuanBi', label: 'Đang chuẩn bị' },
  { id: 'DangGiao', label: 'Đang giao' },
  { id: 'HoanThanh', label: 'Hoàn thành' },
  { id: 'DaHuy', label: 'Đã hủy' },
];

const JOURNEY_STEPS: { status: OrderStatus; label: string }[] = [
  { status: 'ChoXacNhan', label: 'Chờ xác nhận' },
  { status: 'DaXacNhan', label: 'Đã xác nhận' },
  { status: 'DangChuanBi', label: 'Đang chuẩn bị' },
  { status: 'DangGiao', label: 'Đang giao' },
  { status: 'HoanThanh', label: 'Hoàn thành' },
];

const ORDER_DETAIL_HEADING: Record<
  OrderStatus,
  { title: string; colorClass: string }
> = {
  ChoXacNhan: { title: 'Đang chờ xác nhận', colorClass: 'text-amber-600' },
  DaXacNhan: { title: 'Đã xác nhận đơn hàng', colorClass: 'text-blue-600' },
  DangChuanBi: { title: 'Đang chuẩn bị hàng', colorClass: 'text-indigo-600' },
  DangGiao: { title: 'Đơn hàng đang giao', colorClass: 'text-sky-600' },
  HoanThanh: { title: 'Đơn hàng đã hoàn thành', colorClass: 'text-emerald-600' },
  DaHuy: { title: 'Đã hủy đơn hàng', colorClass: 'text-rose-600' },
};

const CANCEL_REASONS = [
  'Tôi muốn thay đổi địa chỉ hoặc số điện thoại nhận hàng',
  'Tôi muốn áp dụng hoặc đổi mã giảm giá khác',
  'Tôi muốn thay đổi sản phẩm hoặc số lượng trong đơn',
  'Đặt nhầm sản phẩm / Tìm thấy lựa chọn phù hợp hơn',
  'Lý do khác',
];

export const CustomerOrdersPage: React.FC = () => {
  const {
    currentUser,
    orders,
    reviews,
    loadOrderDetail,
    cancelCustomerOrder,
    submitReview,
  } = useApp();

  const [statusFilter, setStatusFilter] = useState<'ALL' | OrderStatus>('ALL');
  const [searchQuery, setSearchQuery] = useState('');
  const [orderDateFrom, setOrderDateFrom] = useState('');
  const [orderDateTo, setOrderDateTo] = useState('');
  const [currentPage, setCurrentPage] = useState(1);
  const [selectedOrderId, setSelectedOrderId] = useState<string | null>(null);
  const [feedback, setFeedback] = useState<{ ok: boolean; text: string } | null>(null);

  useEffect(() => {
    if (selectedOrderId) {
      void loadOrderDetail(selectedOrderId);
    }
  }, [selectedOrderId, loadOrderDetail]);

  const pageSize = 6;

  // Cancel Order Modal state (UC-41)
  const [cancellingOrder, setCancellingOrder] = useState<Order | null>(null);
  const [selectedReason, setSelectedReason] = useState(CANCEL_REASONS[0]);
  const [customReason, setCustomReason] = useState('');
  const [cancelError, setCancelError] = useState<string | null>(null);
  const [isCancelling, setIsCancelling] = useState(false);

  // Quick Review Modal state (UC-53 / UC-54, ISS-03, ISS-09, MAJ-06)
  const [reviewingItem, setReviewingItem] = useState<{
    orderId: string;
    productId: string;
    productName: string;
    productImage: string;
  } | null>(null);
  const [reviewRating, setReviewRating] = useState(5);
  const [reviewComment, setReviewComment] = useState('');
  const [reviewImages, setReviewImages] = useState<string[]>([]);
  const [reviewError, setReviewError] = useState<string | null>(null);
  const [isSubmittingReview, setIsSubmittingReview] = useState(false);

  const dateRangeError =
    orderDateFrom && orderDateTo && orderDateFrom > orderDateTo
      ? 'Ngày bắt đầu không được lớn hơn ngày kết thúc.'
      : null;

  const myOrders = useMemo(() => {
    if (!currentUser) return [];
    return orders.filter((o) => o.userId === currentUser.id);
  }, [orders, currentUser]);

  const filteredOrders = useMemo(() => {
    return myOrders.filter((order) => {
      if (statusFilter !== 'ALL' && order.status !== statusFilter) {
        return false;
      }
      if (!dateRangeError) {
        const orderDay = order.createdAt.slice(0, 10);
        if (orderDateFrom && orderDay < orderDateFrom) return false;
        if (orderDateTo && orderDay > orderDateTo) return false;
      }
      if (searchQuery.trim()) {
        const q = searchQuery.toLowerCase().trim();
        const matchCode = order.code.toLowerCase().includes(q);
        const matchProduct = order.items.some((item) =>
          item.productName.toLowerCase().includes(q)
        );
        return matchCode || matchProduct;
      }
      return true;
    });
  }, [myOrders, statusFilter, searchQuery, orderDateFrom, orderDateTo, dateRangeError]);

  const paginatedOrders = useMemo(() => {
    const start = (currentPage - 1) * pageSize;
    return filteredOrders.slice(start, start + pageSize);
  }, [filteredOrders, currentPage]);

  const activeOrder = useMemo(() => {
    if (selectedOrderId) {
      const found = myOrders.find((o) => o.id === selectedOrderId);
      if (found) return found;
    }
    return paginatedOrders[0] || filteredOrders[0] || null;
  }, [myOrders, paginatedOrders, filteredOrders, selectedOrderId]);

  if (!currentUser) {
    return (
      <div className="max-w-md mx-auto my-12 bg-white rounded-3xl border border-zinc-200/80 p-8 text-center space-y-4">
        <div className="w-12 h-12 rounded-2xl bg-zinc-100 text-zinc-500 flex items-center justify-center mx-auto">
          <Package className="w-6 h-6" />
        </div>
        <h2 className="text-lg font-bold text-zinc-900">
          Vui lòng đăng nhập để xem đơn hàng
        </h2>
        <p className="text-[13px] text-zinc-500">
          Theo dõi tiến trình vận chuyển, hủy đơn hoàn kho hoặc đánh giá sản phẩm sau khi mua.
        </p>
        <Link
          to="/auth"
          className="inline-flex items-center justify-center px-5 py-2.5 rounded-full bg-zinc-900 text-white text-[13px] font-semibold hover:bg-zinc-800 transition-colors"
        >
          Đăng nhập ngay
        </Link>
      </div>
    );
  }

  if (currentUser.role !== 'KhachHang') {
    return (
      <Navigate
        to={currentUser.role === 'NhanVien' ? '/portal/orders' : '/portal'}
        replace
      />
    );
  }

  const handleConfirmCancel = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!cancellingOrder || isCancelling) return;
    const finalReason =
      selectedReason === 'Lý do khác' ? customReason.trim() : selectedReason;
    if (finalReason.length < 3) {
      setCancelError('Vui lòng nhập lý do hủy đơn tối thiểu 3 ký tự.');
      return;
    }
    setCancelError(null);
    setIsCancelling(true);
    try {
      const res = await cancelCustomerOrder(cancellingOrder.id, finalReason);
      if (res.ok) {
        setFeedback({ ok: true, text: res.message });
        setCancellingOrder(null);
        setCustomReason('');
      } else {
        setCancelError(res.message);
      }
    } finally {
      setIsCancelling(false);
    }
  };

  const openReviewModal = (
    orderId: string,
    item: {
      productId: string;
      productName: string;
      productImage: string;
    }
  ) => {
    const existing = reviews.find(
      (r) =>
        r.orderId === orderId &&
        r.productId === item.productId &&
        r.userId === currentUser.id
    );
    setReviewError(null);
    setReviewingItem({ orderId, ...item });
    setReviewRating(existing ? existing.rating : 5);
    setReviewComment(existing ? existing.comment : '');
    setReviewImages(existing?.images || []);
  };

  const handleReviewSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!reviewingItem || isSubmittingReview) return;
    if (!reviewComment.trim()) {
      setReviewError('Vui lòng nhập nhận xét chi tiết.');
      return;
    }

    setReviewError(null);
    setIsSubmittingReview(true);
    try {
      const res = await submitReview(
        reviewingItem.productId,
        reviewRating,
        reviewComment,
        reviewImages,
        reviewingItem.orderId
      );
      if (res.ok) {
        setFeedback({ ok: true, text: res.message });
        setReviewingItem(null);
      } else {
        setReviewError(res.message);
      }
    } finally {
      setIsSubmittingReview(false);
    }
  };

  const getStepIndex = (status: OrderStatus) =>
    JOURNEY_STEPS.findIndex((s) => s.status === status);

  return (
    <div className="space-y-6 pb-16">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-zinc-900 tracking-tight">
          Đơn hàng của tôi ({myOrders.length})
        </h1>
        <p className="text-[13px] text-zinc-500 mt-0.5">
          Theo dõi và quản lý các đơn hàng
        </p>
      </div>

      {feedback && (
        <div
          className={`p-3.5 rounded-2xl border text-[13px] flex items-center justify-between gap-3 ${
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

      {/* Search, Date Range & Status Filter Bar (UC-38, ISS-12) */}
      <div className="bg-white rounded-3xl border border-zinc-200/80 p-4 space-y-3">
        <div className="flex flex-col md:flex-row items-stretch md:items-center justify-between gap-3">
          <div className="relative flex-1 max-w-md">
            <Search className="w-4 h-4 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2" />
            <input
              type="text"
              value={searchQuery}
              onChange={(e) => {
                setSearchQuery(e.target.value);
                setCurrentPage(1);
              }}
              placeholder="Tìm theo mã đơn, hoặc tên sản phẩm..."
              className="w-full h-10 pl-10 pr-4 rounded-full bg-[#f4f4f5] text-[13px] text-zinc-900 placeholder:text-zinc-400 focus:outline-none focus:bg-white border border-transparent focus:border-zinc-300"
            />
          </div>

          <div className="flex flex-wrap items-center gap-2 text-[12px]">
            <span className="text-zinc-500">Ngày đặt:</span>
            <input
              type="date"
              value={orderDateFrom}
              onChange={(e) => {
                setOrderDateFrom(e.target.value);
                setCurrentPage(1);
              }}
              aria-label="Từ ngày"
              className="h-9 px-3 rounded-full bg-[#f4f4f5] text-zinc-800 border border-transparent focus:border-zinc-300 focus:bg-white focus:outline-none"
            />
            <span className="text-zinc-400">–</span>
            <input
              type="date"
              value={orderDateTo}
              onChange={(e) => {
                setOrderDateTo(e.target.value);
                setCurrentPage(1);
              }}
              aria-label="Đến ngày"
              className="h-9 px-3 rounded-full bg-[#f4f4f5] text-zinc-800 border border-transparent focus:border-zinc-300 focus:bg-white focus:outline-none"
            />
            {(orderDateFrom || orderDateTo) && (
              <button
                type="button"
                onClick={() => {
                  setOrderDateFrom('');
                  setOrderDateTo('');
                  setCurrentPage(1);
                }}
                className="h-9 px-3 rounded-full bg-zinc-100 hover:bg-zinc-200 text-zinc-600 font-medium"
              >
                Xóa ngày
              </button>
            )}
          </div>
        </div>

        {dateRangeError && (
          <p className="text-[12px] text-rose-600">{dateRangeError}</p>
        )}

        <div className="flex items-center gap-1.5 overflow-x-auto no-scrollbar pb-0.5">
          {STATUS_TABS.map((tab) => {
            const count =
              tab.id === 'ALL'
                ? myOrders.length
                : myOrders.filter((o) => o.status === tab.id).length;
            const active = statusFilter === tab.id;
            return (
              <button
                key={tab.id}
                type="button"
                onClick={() => {
                  setStatusFilter(tab.id);
                  setCurrentPage(1);
                }}
                className={`px-3.5 py-1.5 rounded-full text-[12px] font-medium whitespace-nowrap transition-colors ${
                  active
                    ? 'bg-zinc-900 text-white'
                    : 'bg-[#f4f4f5] text-zinc-600 hover:text-zinc-900'
                }`}
              >
                {tab.label} ({count})
              </button>
            );
          })}
        </div>
      </div>

      {/* Main Master-Detail View */}
      {filteredOrders.length === 0 ? (
        <div className="bg-white rounded-3xl border border-zinc-200/80 p-12 text-center max-w-md mx-auto">
          <Package className="w-8 h-8 text-zinc-400 mx-auto mb-3" />
          <h3 className="text-[15px] font-bold text-zinc-900">
            Không có đơn hàng nào trong mục này
          </h3>
          <p className="text-[13px] text-zinc-500 mt-1 mb-5">
            Bạn có thể chọn tab &ldquo;Tất cả&rdquo; hoặc đặt mua thêm sản phẩm mới tại cửa hàng.
          </p>
          <Link
            to="/"
            className="inline-flex items-center px-5 py-2.5 rounded-full bg-zinc-900 text-white text-[13px] font-semibold"
          >
            Khám phá cửa hàng
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
          {/* Left Column: Orders List (UC-38, ISS-19) */}
          <div className="lg:col-span-5 space-y-3">
            {paginatedOrders.map((order) => {
              const meta = ORDER_STATUS_META[order.status];
              const isSelected = activeOrder?.id === order.id;

              return (
                <button
                  key={order.id}
                  type="button"
                  onClick={() => setSelectedOrderId(order.id)}
                  className={`w-full text-left bg-white rounded-3xl border p-4 transition-all space-y-3 ${
                    isSelected
                      ? 'border-zinc-900 shadow-sm ring-1 ring-zinc-900/5'
                      : 'border-zinc-200/80 hover:border-zinc-300'
                  }`}
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="font-mono text-[13px] font-bold text-zinc-900">
                      #{order.code}
                    </span>
                    <span
                      className={`px-2.5 py-0.5 rounded-full text-[11px] font-semibold ${meta.badgeClass}`}
                    >
                      {meta.label}
                    </span>
                  </div>

                  {/* First item preview */}
                  <div className="flex items-center gap-3">
                    <img
                      src={order.items[0]?.productImage}
                      alt={order.items[0]?.productName}
                      className="w-12 h-12 rounded-xl object-cover bg-zinc-100 border border-zinc-200/60 shrink-0"
                    />
                    <div className="min-w-0 flex-1">
                      <div className="text-[13px] font-semibold text-zinc-900 truncate">
                        {order.items[0]?.productName}
                      </div>
                      <div className="text-[12px] text-zinc-500">
                        {order.items.length > 1
                          ? `Cùng ${order.items.length - 1} sản phẩm khác`
                          : `Số lượng: x${order.items[0]?.quantity}`}
                      </div>
                    </div>
                    <ChevronRight className="w-4 h-4 text-zinc-400 shrink-0" />
                  </div>

                  <div className="pt-2.5 border-t border-zinc-100 flex items-center justify-between text-[12px]">
                    <span className="text-zinc-400">
                      {formatDateTime(order.createdAt)}
                    </span>
                    <span className="font-bold text-zinc-900">
                      {formatVND(order.totalAmount)}
                    </span>
                  </div>
                </button>
              );
            })}

            <PaginationBar
              currentPage={currentPage}
              totalItems={filteredOrders.length}
              pageSize={pageSize}
              onPageChange={setCurrentPage}
              itemLabel="đơn hàng"
            />
          </div>

          {/* Right Column: Order Detail & Timeline */}
          {activeOrder && (
            <div className="lg:col-span-7 bg-white rounded-3xl border border-zinc-200/80 p-6 sm:p-7 space-y-5">
              {/* Top Status Header */}
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <div className="text-[11px] font-medium uppercase tracking-wider text-zinc-400">
                    MÃ ĐƠN: {activeOrder.code}
                  </div>
                  <h2
                    className={`text-xl font-bold tracking-tight mt-0.5 ${
                      ORDER_DETAIL_HEADING[activeOrder.status].colorClass
                    }`}
                  >
                    {ORDER_DETAIL_HEADING[activeOrder.status].title}
                  </h2>
                  <div className="text-[12px] text-zinc-400 mt-0.5">
                    Đặt lúc: {formatDateTime(activeOrder.createdAt)}
                  </div>
                  {activeOrder.status === 'DaHuy' && activeOrder.cancelReason && (
                    <div className="text-[12px] text-zinc-600 mt-1.5">
                      Lý do: <strong className="text-zinc-900">{activeOrder.cancelReason}</strong>
                    </div>
                  )}
                </div>

                {/* Cancel Order Action */}
                {(activeOrder.status === 'ChoXacNhan' ||
                  activeOrder.status === 'DaXacNhan' ||
                  activeOrder.status === 'DangChuanBi') && (
                  <button
                    type="button"
                    onClick={() => setCancellingOrder(activeOrder)}
                    className="inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-rose-50 hover:bg-rose-100 text-rose-700 text-[12px] font-semibold transition-colors"
                  >
                    <XCircle className="w-4 h-4" />
                    Hủy đơn hàng
                  </button>
                )}
              </div>

              {/* Order Progress Stepper (non-cancelled) + Compact Timeline */}
              <div className="space-y-4">
                {activeOrder.status !== 'DaHuy' && (
                  <div className="grid grid-cols-5 gap-2 pt-1">
                    {JOURNEY_STEPS.map((step, idx) => {
                      const currentIdx = getStepIndex(activeOrder.status);
                      const isDone = idx <= currentIdx;
                      const isCurrent = idx === currentIdx;
                      return (
                        <div key={step.status} className="text-center space-y-1.5">
                          <div
                            className={`h-1.5 rounded-full transition-colors ${
                              isDone ? 'bg-zinc-900' : 'bg-zinc-200'
                            }`}
                          />
                          <div
                            className={`text-[11px] font-medium ${
                              isCurrent
                                ? 'text-zinc-900 font-bold'
                                : isDone
                                ? 'text-zinc-700'
                                : 'text-zinc-400'
                            }`}
                          >
                            {step.label}
                          </div>
                        </div>
                      );
                    })}
                  </div>
                )}

                <div className="bg-[#f8f9fa] rounded-2xl border border-zinc-200/60 p-4 space-y-3">
                  {[...activeOrder.timeline].reverse().map((entry, idx) => {
                    const entryMeta = ORDER_STATUS_META[entry.status];
                    return (
                      <div key={idx} className="flex items-start gap-3 text-[12px]">
                        <div
                          className={`w-2 h-2 rounded-full mt-1.5 shrink-0 ${
                            idx === 0 ? 'bg-zinc-900 ring-4 ring-zinc-900/10' : 'bg-zinc-300'
                          }`}
                        />
                        <div className="flex-1 space-y-0.5">
                          <div className="flex flex-wrap items-center gap-2">
                            <span className="font-semibold text-zinc-900">
                              {entry.note}
                            </span>
                            <span
                              className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${entryMeta.badgeClass}`}
                            >
                              {entryMeta.label}
                            </span>
                          </div>
                          <div className="text-zinc-400 text-[11px]">
                            {formatDateTime(entry.timestamp)}
                          </div>
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>

              {/* Order Items + Review Trigger */}
              <div className="divide-y divide-zinc-100 border border-zinc-200/70 rounded-2xl overflow-hidden">
                {activeOrder.items.map((item) => {
                  const existingReview = reviews.find(
                    (r) =>
                      r.orderId === activeOrder.id &&
                      r.productId === item.productId &&
                      r.userId === currentUser.id
                  );

                  return (
                    <div
                      key={item.productId}
                      className="p-3.5 bg-white flex flex-wrap items-center justify-between gap-3"
                    >
                      <div className="flex items-center gap-3 min-w-0">
                        <img
                          src={item.productImage}
                          alt={item.productName}
                          className="w-12 h-12 rounded-xl object-contain p-1 bg-white border border-zinc-200/60 shrink-0"
                        />
                        <div className="min-w-0">
                          <Link
                            to={`/product/${item.productId}`}
                            className="text-[13px] font-bold text-zinc-900 hover:text-blue-600 line-clamp-1"
                          >
                            {item.productName}
                          </Link>
                          <div className="text-[12px] text-zinc-500 mt-0.5">
                            {formatVND(item.priceAtOrder)} × {item.quantity}
                          </div>
                        </div>
                      </div>

                      <div className="flex items-center gap-3 ml-auto">
                        <div className="text-right">
                          <div className="text-[13px] font-bold text-zinc-900">
                            {formatVND(item.priceAtOrder * item.quantity)}
                          </div>
                        </div>

                        {activeOrder.status === 'HoanThanh' && (
                          <button
                            type="button"
                            onClick={() => openReviewModal(activeOrder.id, item)}
                            className="inline-flex items-center gap-1 px-3 py-1.5 rounded-full bg-[#f4f4f5] hover:bg-zinc-900 hover:text-white text-zinc-800 text-[12px] font-medium transition-colors"
                          >
                            <Star className="w-3.5 h-3.5" />
                            <span>
                              {existingReview ? 'Sửa đánh giá' : 'Đánh giá'}
                            </span>
                          </button>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>

              {/* Payment & Shipping Summary (Stacked) */}
              <div className="space-y-3">
                <div className="p-4 rounded-2xl bg-[#f8f9fa] border border-zinc-200/60 space-y-1.5 text-[12px]">
                  <div className="flex items-center gap-1.5 font-bold text-zinc-900">
                    <CreditCard className="w-3.5 h-3.5 text-zinc-500" />
                    <span>Thanh toán & Tổng kết</span>
                  </div>
                  <div className="text-zinc-600">
                    Phương thức:{' '}
                    <span className="font-semibold text-zinc-900">
                      {PAYMENT_METHOD_LABELS[activeOrder.paymentMethod]}
                    </span>
                  </div>
                  <div className="flex justify-between text-zinc-600">
                    <span>Tạm tính:</span>
                    <span>{formatVND(activeOrder.subtotal)}</span>
                  </div>
                  {activeOrder.discountAmount > 0 && (
                    <div className="flex justify-between text-emerald-700">
                      <span>Voucher ({activeOrder.voucherCode}):</span>
                      <span>-{formatVND(activeOrder.discountAmount)}</span>
                    </div>
                  )}
                  <div className="flex justify-between pt-2 border-t border-zinc-200/80 text-[13px] font-bold text-zinc-900">
                    <span>Tổng thanh toán:</span>
                    <span>{formatVND(activeOrder.totalAmount)}</span>
                  </div>
                </div>

                <div className="p-4 rounded-2xl bg-[#f8f9fa] border border-zinc-200/60 space-y-1.5 text-[12px]">
                  <div className="flex items-center gap-1.5 font-bold text-zinc-900">
                    <MapPin className="w-3.5 h-3.5 text-zinc-500" />
                    <span>Địa chỉ nhận hàng</span>
                  </div>
                  <div className="font-semibold text-zinc-800">
                    {activeOrder.shippingAddress.recipientName} •{' '}
                    {activeOrder.shippingAddress.phone}
                  </div>
                  <div className="text-zinc-600 leading-relaxed">
                    {activeOrder.shippingAddress.detailAddress},{' '}
                    {activeOrder.shippingAddress.ward},{' '}
                    {activeOrder.shippingAddress.district},{' '}
                    {activeOrder.shippingAddress.province}
                  </div>
                </div>
              </div>
            </div>
          )}
        </div>
      )}

      {/* Cancel Order Modal (UC-41) */}
      {cancellingOrder && (
        <div className="fixed inset-0 z-50 bg-black/40 backdrop-blur-[2px] flex items-center justify-center p-4">
          <form
            onSubmit={handleConfirmCancel}
            className="bg-white rounded-3xl border border-zinc-200/80 max-w-md w-full p-6 shadow-xl space-y-4"
          >
            <div className="flex items-center justify-between">
              <h3 className="text-base font-bold text-zinc-900">
                Hủy đơn hàng #{cancellingOrder.code}
              </h3>
              <button
                type="button"
                onClick={() => setCancellingOrder(null)}
                className="w-8 h-8 rounded-full bg-zinc-100 text-zinc-500 flex items-center justify-center"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            {cancelError && (
              <div className="p-3 rounded-xl bg-rose-50 border border-rose-200 text-rose-700 text-xs flex items-center gap-2">
                <AlertCircle className="w-4 h-4 shrink-0" />
                <span>{cancelError}</span>
              </div>
            )}

            <p className="text-[12px] text-zinc-600 bg-amber-50/80 border border-amber-200/70 p-3 rounded-2xl">
              Khi hủy đơn, hệ thống sẽ <strong>tự động hoàn lại số lượng tồn kho</strong> của các sản phẩm và <strong>hoàn lại lượt sử dụng mã giảm giá</strong> (nếu có).
            </p>

            <div className="space-y-2">
              <label className="block text-[12px] font-semibold text-zinc-700">
                Chọn lý do hủy đơn hàng *
              </label>
              {CANCEL_REASONS.map((reason) => (
                <label
                  key={reason}
                  className="flex items-center gap-2.5 p-2.5 rounded-xl border border-zinc-200/80 text-[12px] text-zinc-800 cursor-pointer hover:bg-zinc-50"
                >
                  <input
                    type="radio"
                    name="cancelReason"
                    checked={selectedReason === reason}
                    onChange={() => setSelectedReason(reason)}
                  />
                  <span>{reason}</span>
                </label>
              ))}

              {selectedReason === 'Lý do khác' && (
                <textarea
                  rows={2}
                  value={customReason}
                  onChange={(e) => setCustomReason(e.target.value)}
                  placeholder="Nhập lý do cụ thể của bạn..."
                  className="w-full p-3 rounded-xl bg-[#f8f9fa] border border-zinc-200 text-[12px] focus:outline-none focus:bg-white"
                />
              )}
            </div>

            <div className="flex items-center justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setCancellingOrder(null)}
                className="px-4 py-2 rounded-full border border-zinc-200 text-[12px] font-medium text-zinc-700"
              >
                Quay lại
              </button>
              <button
                type="submit"
                disabled={isCancelling}
                className="px-5 py-2 rounded-full bg-rose-600 hover:bg-rose-700 text-white text-[12px] font-semibold disabled:opacity-50"
              >
                {isCancelling ? 'Đang hủy đơn...' : 'Xác nhận hủy đơn'}
              </button>
            </div>
          </form>
        </div>
      )}

      {/* Quick Product Review Modal from Completed Order (UC-53 / UC-54) */}
      {reviewingItem && (
        <div className="fixed inset-0 z-50 bg-black/40 backdrop-blur-[2px] flex items-center justify-center p-4">
          <form
            onSubmit={handleReviewSubmit}
            className="bg-white rounded-3xl border border-zinc-200/80 max-w-md w-full p-6 shadow-xl space-y-4"
          >
            <div className="flex items-center justify-between">
              <h3 className="text-base font-bold text-zinc-900">
                Đánh giá sản phẩm
              </h3>
              <button
                type="button"
                onClick={() => setReviewingItem(null)}
                className="w-8 h-8 rounded-full bg-zinc-100 text-zinc-500 flex items-center justify-center"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            {reviewError && (
              <div className="p-3 rounded-xl bg-rose-50 border border-rose-200 text-rose-700 text-xs flex items-center gap-2">
                <AlertCircle className="w-4 h-4 shrink-0" />
                <span>{reviewError}</span>
              </div>
            )}

            <div className="flex items-center gap-3 p-3 rounded-2xl bg-[#f8f9fa] border border-zinc-200/60">
              <img
                src={reviewingItem.productImage}
                alt={reviewingItem.productName}
                className="w-12 h-12 rounded-xl object-cover"
              />
              <div className="text-[13px] font-bold text-zinc-900">
                {reviewingItem.productName}
              </div>
            </div>

            <div>
              <label className="block text-[12px] font-semibold text-zinc-700 mb-2">
                Mức độ hài lòng của bạn *
              </label>
              <div className="flex items-center gap-2">
                {[1, 2, 3, 4, 5].map((star) => (
                  <button
                    key={star}
                    type="button"
                    onClick={() => setReviewRating(star)}
                    className={`p-2 rounded-xl border transition-colors ${
                      star <= reviewRating
                        ? 'bg-amber-50 border-amber-300 text-amber-500'
                        : 'bg-zinc-50 border-zinc-200 text-zinc-300'
                    }`}
                  >
                    <Star className="w-5 h-5 fill-current" />
                  </button>
                ))}
                <span className="text-[12px] font-semibold text-zinc-700 ml-2">
                  {reviewRating} / 5 sao
                </span>
              </div>
            </div>

            <div>
              <label className="block text-[12px] font-semibold text-zinc-700 mb-1">
                Nhận xét chi tiết (tối đa 2000 ký tự) *
              </label>
              <textarea
                rows={3}
                maxLength={2000}
                value={reviewComment}
                onChange={(e) => setReviewComment(e.target.value)}
                placeholder="Chia sẻ trải nghiệm thực tế của bạn về sản phẩm..."
                className="w-full p-3 rounded-2xl bg-[#f8f9fa] border border-zinc-200 text-[13px] focus:outline-none focus:bg-white focus:border-zinc-900"
              />
              <div className="text-right text-[11px] text-zinc-400 mt-0.5">
                {reviewComment.length} / 2000 ký tự
              </div>
            </div>

            <ImageUploadField
              multiple
              uploadFolder="reviews"
              label="Hình ảnh thực tế (tùy chọn)"
              values={reviewImages}
              onChange={setReviewImages}
              maxFiles={1}
              helperText="Tối đa 1 ảnh (.JPG, .PNG, .WEBP, ≤ 5MB)"
            />

            <div className="flex items-center justify-end gap-2 pt-1">
              <button
                type="button"
                onClick={() => setReviewingItem(null)}
                className="px-4 py-2 rounded-full border border-zinc-200 text-[12px] font-medium text-zinc-700"
              >
                Đóng
              </button>
              <button
                type="submit"
                disabled={isSubmittingReview}
                className="px-5 py-2 rounded-full bg-zinc-900 hover:bg-zinc-800 text-white text-[12px] font-semibold disabled:opacity-50"
              >
                {isSubmittingReview ? 'Đang gửi...' : 'Gửi đánh giá'}
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
};
