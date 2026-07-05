export interface TopProduct {
  productId: number;
  productName: string;
  totalQuantitySold: number;
  totalRevenue: number;
}

export interface RevenueByMonth {
  year: number;
  month: number;
  monthLabel: string;
  revenue: number;
}

export interface Dashboard {
  totalRevenue: number;
  todayRevenue: number;
  totalOrders: number;
  pendingOrders: number;
  paidOrders: number;
  cancelledOrders: number;
  top5Products: TopProduct[];
  revenueByMonth: RevenueByMonth[];
}
