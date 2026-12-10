export interface VnDistrict {
  name: string;
  wards: string[];
  inDeliveryZone: boolean;
}

export interface VnProvince {
  name: string;
  districts: VnDistrict[];
}

export const DEFAULT_DELIVERY_PROVINCE = 'Thành phố Hà Nội';

export const VN_LOCATIONS: VnProvince[] = [
  {
    name: 'Thành phố Hà Nội',
    districts: [
      {
        name: 'Quận Hoàn Kiếm',
        wards: [
          'Phường Tràng Tiền',
          'Phường Hàng Bạc',
          'Phường Hàng Bài',
          'Phường Hàng Bông',
          'Phường Hàng Đào',
          'Phường Cửa Nam',
          'Phường Lý Thái Tổ',
          'Phường Phan Chu Trinh',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Ba Đình',
        wards: [
          'Phường Điện Biên',
          'Phường Đội Cấn',
          'Phường Kim Mã',
          'Phường Liễu Giai',
          'Phường Ngọc Hà',
          'Phường Ngọc Khánh',
          'Phường Quán Thánh',
          'Phường Thành Công',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Đống Đa',
        wards: [
          'Phường Láng Hạ',
          'Phường Láng Thượng',
          'Phường Ô Chợ Dừa',
          'Phường Quang Trung',
          'Phường Thái Hà',
          'Phường Trung Liệt',
          'Phường Khâm Thiên',
          'Phường Phương Mai',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Hai Bà Trưng',
        wards: [
          'Phường Bách Khoa',
          'Phường Bạch Mai',
          'Phường Lê Đại Hành',
          'Phường Minh Khai',
          'Phường Phố Huế',
          'Phường Thanh Nhàn',
          'Phường Trương Định',
          'Phường Vĩnh Tuy',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Cầu Giấy',
        wards: [
          'Phường Dịch Vọng',
          'Phường Dịch Vọng Hậu',
          'Phường Mai Dịch',
          'Phường Nghĩa Đô',
          'Phường Nghĩa Tân',
          'Phường Quan Hoa',
          'Phường Trung Hòa',
          'Phường Yên Hòa',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Thanh Xuân',
        wards: [
          'Phường Hạ Đình',
          'Phường Khương Đình',
          'Phường Khương Mai',
          'Phường Khương Trung',
          'Phường Nhân Chính',
          'Phường Phương Liệt',
          'Phường Thanh Xuân Bắc',
          'Phường Thanh Xuân Trung',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Hoàng Mai',
        wards: [
          'Phường Đại Kim',
          'Phường Định Công',
          'Phường Giáp Bát',
          'Phường Hoàng Liệt',
          'Phường Hoàng Văn Thụ',
          'Phường Mai Động',
          'Phường Tân Mai',
          'Phường Vĩnh Hưng',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Tây Hồ',
        wards: [
          'Phường Bưởi',
          'Phường Nhật Tân',
          'Phường Phú Thượng',
          'Phường Quảng An',
          'Phường Thụy Khuê',
          'Phường Tứ Liên',
          'Phường Xuân La',
          'Phường Yên Phụ',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Long Biên',
        wards: [
          'Phường Bồ Đề',
          'Phường Đức Giang',
          'Phường Gia Thụy',
          'Phường Long Biên',
          'Phường Ngọc Lâm',
          'Phường Ngọc Thụy',
          'Phường Sài Đồng',
          'Phường Việt Hưng',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Nam Từ Liêm',
        wards: [
          'Phường Cầu Diễn',
          'Phường Đại Mỗ',
          'Phường Mễ Trì',
          'Phường Mỹ Đình 1',
          'Phường Mỹ Đình 2',
          'Phường Phú Đô',
          'Phường Tây Mỗ',
          'Phường Trung Văn',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Bắc Từ Liêm',
        wards: [
          'Phường Cổ Nhuế 1',
          'Phường Cổ Nhuế 2',
          'Phường Đông Ngạc',
          'Phường Đức Thắng',
          'Phường Minh Khai',
          'Phường Phú Diễn',
          'Phường Phúc Diễn',
          'Phường Xuân Đỉnh',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Quận Hà Đông',
        wards: [
          'Phường Dương Nội',
          'Phường Hà Cầu',
          'Phường Kiến Hưng',
          'Phường La Khê',
          'Phường Mộ Lao',
          'Phường Nguyễn Trãi',
          'Phường Quang Trung',
          'Phường Văn Quán',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Thị xã Sơn Tây',
        wards: [
          'Phường Lê Lợi',
          'Phường Ngô Quyền',
          'Phường Phú Thịnh',
          'Phường Quang Trung',
          'Phường Sơn Lộc',
          'Xã Cổ Đông',
          'Xã Đường Lâm',
          'Xã Kim Sơn',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Gia Lâm',
        wards: [
          'Thị trấn Trâu Quỳ',
          'Thị trấn Yên Viên',
          'Xã Bát Tràng',
          'Xã Cổ Bi',
          'Xã Đa Tốn',
          'Xã Đặng Xá',
          'Xã Dương Xá',
          'Xã Kiêu Kỵ',
          'Xã Ninh Hiệp',
          'Xã Phù Đổng',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Đông Anh',
        wards: [
          'Thị trấn Đông Anh',
          'Xã Cổ Loa',
          'Xã Hải Bối',
          'Xã Kim Chung',
          'Xã Kim Nỗ',
          'Xã Mai Lâm',
          'Xã Nguyên Khê',
          'Xã Tiên Dương',
          'Xã Uy Nỗ',
          'Xã Vĩnh Ngọc',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Thanh Trì',
        wards: [
          'Thị trấn Văn Điển',
          'Xã Đại Áng',
          'Xã Đông Mỹ',
          'Xã Hữu Hòa',
          'Xã Liên Ninh',
          'Xã Ngọc Hồi',
          'Xã Ngũ Hiệp',
          'Xã Tả Thanh Oai',
          'Xã Tam Hiệp',
          'Xã Tân Triều',
          'Xã Thanh Liệt',
          'Xã Tứ Hiệp',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Hoài Đức',
        wards: [
          'Thị trấn Trạm Trôi',
          'Xã An Khánh',
          'Xã An Thượng',
          'Xã Di Trạch',
          'Xã Đức Giang',
          'Xã Dương Liễu',
          'Xã Kim Chung',
          'Xã La Phù',
          'Xã Sơn Đồng',
          'Xã Vân Canh',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Đan Phượng',
        wards: [
          'Thị trấn Phùng',
          'Xã Đan Phượng',
          'Xã Đồng Tháp',
          'Xã Hạ Mỗ',
          'Xã Hồng Hà',
          'Xã Liên Hà',
          'Xã Song Phượng',
          'Xã Tân Hội',
          'Xã Tân Lập',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Mê Linh',
        wards: [
          'Thị trấn Chi Đông',
          'Thị trấn Quang Minh',
          'Xã Chu Phan',
          'Xã Đại Thịnh',
          'Xã Hoàng Kim',
          'Xã Kim Hoa',
          'Xã Mê Linh',
          'Xã Thanh Lâm',
          'Xã Tiền Phong',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Sóc Sơn',
        wards: [
          'Thị trấn Sóc Sơn',
          'Xã Bắc Phú',
          'Xã Đông Xuân',
          'Xã Đức Hòa',
          'Xã Hiền Ninh',
          'Xã Mai Đình',
          'Xã Minh Phú',
          'Xã Phù Linh',
          'Xã Phú Minh',
          'Xã Tiên Dược',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Thường Tín',
        wards: [
          'Thị trấn Thường Tín',
          'Xã Duyên Thái',
          'Xã Hà Hồi',
          'Xã Hiền Giang',
          'Xã Hòa Bình',
          'Xã Hồng Vân',
          'Xã Liên Phương',
          'Xã Nhị Khê',
          'Xã Văn Bình',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Thanh Oai',
        wards: [
          'Thị trấn Kim Bài',
          'Xã Bích Hòa',
          'Xã Bình Minh',
          'Xã Cao Viên',
          'Xã Cự Khê',
          'Xã Dân Hòa',
          'Xã Phương Trung',
          'Xã Tam Hưng',
          'Xã Thanh Mai',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Chương Mỹ',
        wards: [
          'Thị trấn Chúc Sơn',
          'Thị trấn Xuân Mai',
          'Xã Đại Yên',
          'Xã Đông Phương Yên',
          'Xã Hoàng Diệu',
          'Xã Ngọc Hòa',
          'Xã Phụng Châu',
          'Xã Tiên Phương',
          'Xã Thủy Xuân Tiên',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Quốc Oai',
        wards: [
          'Thị trấn Quốc Oai',
          'Xã Cấn Hữu',
          'Xã Cộng Hòa',
          'Xã Đại Thành',
          'Xã Đông Xuân',
          'Xã Ngọc Liệp',
          'Xã Phú Cát',
          'Xã Sài Sơn',
          'Xã Thạch Thán',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Thạch Thất',
        wards: [
          'Thị trấn Liên Quan',
          'Xã Bình Phú',
          'Xã Cần Kiệm',
          'Xã Chàng Sơn',
          'Xã Đại Đồng',
          'Xã Đồng Trúc',
          'Xã Hạ Bằng',
          'Xã Hữu Bằng',
          'Xã Phùng Xá',
          'Xã Tân Xã',
          'Xã Thạch Hòa',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Phú Xuyên',
        wards: [
          'Thị trấn Phú Minh',
          'Thị trấn Phú Xuyên',
          'Xã Bạch Hạ',
          'Xã Châu Can',
          'Xã Đại Thắng',
          'Xã Hoàng Long',
          'Xã Minh Tân',
          'Xã Nam Phong',
          'Xã Phú Túc',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Phúc Thọ',
        wards: [
          'Thị trấn Phúc Thọ',
          'Xã Hát Môn',
          'Xã Liên Hiệp',
          'Xã Long Xuyên',
          'Xã Ngọc Tảo',
          'Xã Phụng Thượng',
          'Xã Sen Phương',
          'Xã Tam Hiệp',
          'Xã Võng Xuyên',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Ba Vì',
        wards: [
          'Thị trấn Tây Đằng',
          'Xã Ba Trại',
          'Xã Ba Vì',
          'Xã Cẩm Lĩnh',
          'Xã Cổ Đô',
          'Xã Minh Châu',
          'Xã Phú Sơn',
          'Xã Tản Lĩnh',
          'Xã Vật Lại',
          'Xã Vân Hòa',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Ứng Hòa',
        wards: [
          'Thị trấn Vân Đình',
          'Xã Cao Thành',
          'Xã Đại Cường',
          'Xã Đông Lỗ',
          'Xã Hòa Lâm',
          'Xã Hòa Nam',
          'Xã Liên Bạt',
          'Xã Phương Tú',
          'Xã Trầm Lộng',
        ],
        inDeliveryZone: true,
      },
      {
        name: 'Huyện Mỹ Đức',
        wards: [
          'Thị trấn Đại Nghĩa',
          'Xã An Mỹ',
          'Xã An Phú',
          'Xã Bột Xuyên',
          'Xã Đốc Tín',
          'Xã Hương Sơn',
          'Xã Lê Thanh',
          'Xã Phù Lưu Tế',
          'Xã Tuy Lai',
        ],
        inDeliveryZone: true,
      },
    ],
  },
];

export function normalizeProvinceName(provinceName: string): string {
  const normalized = (provinceName || '').trim().toLowerCase();
  if (
    normalized === 'hà nội' ||
    normalized === 'thành phố hà nội' ||
    normalized === 'tp. hà nội' ||
    normalized === 'tp hà nội'
  ) {
    return DEFAULT_DELIVERY_PROVINCE;
  }
  return (provinceName || '').trim();
}

export function getDistrictsByProvince(provinceName: string): VnDistrict[] {
  const canonical = normalizeProvinceName(provinceName);
  const found = VN_LOCATIONS.find((p) => p.name === canonical);
  return found ? found.districts : [];
}

export function getWardsByDistrict(provinceName: string, districtName: string): string[] {
  const districts = getDistrictsByProvince(provinceName);
  const found = districts.find((d) => d.name === districtName);
  return found ? found.wards : [];
}

/**
 * Kiểm tra khu vực hỗ trợ giao hàng: chỉ giao hàng trong phạm vi Thành phố Hà Nội.
 */
export function isAddressInDeliveryZone(province: string, _district?: string): boolean {
  const canonical = normalizeProvinceName(province);
  return canonical === DEFAULT_DELIVERY_PROVINCE;
}
