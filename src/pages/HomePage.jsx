import { useEffect, useState } from 'react';
import productApi from '../api/productApi';

const HomePage = () => {
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchProducts = async () => {
      try {
        const response = await productApi.getAll();
        setProducts(response.data);
      } catch (error) {
        console.error("Lỗi khi tải danh sách:", error);
      } finally {
        setLoading(false);
      }
    };
    fetchProducts();
  }, []);

  if (loading) return <div className="text-center mt-10">Đang tải dữ liệu...</div>;

  return (
    <div className="max-w-6xl mx-auto mt-10 p-4">
      <h2 className="text-3xl font-bold mb-6 text-gray-800">Danh sách sản phẩm</h2>
      
      {products.length === 0 ? (
        <p className="text-gray-500">Chưa có sản phẩm nào.</p>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {products.map((product) => (
            <div key={product.productId} className="bg-white rounded-xl shadow-md overflow-hidden hover:shadow-xl transition duration-300">
              <div className="p-6">
                <div className="uppercase tracking-wide text-sm text-indigo-500 font-semibold">
                  {product.categoryName || "Danh mục khác"}
                </div>
                <h3 className="mt-1 text-xl font-medium text-gray-900 leading-tight truncate">
                  {product.productName}
                </h3>
                <p className="mt-2 text-gray-600">
                  Giá: <span className="text-red-500 font-bold text-lg">
                    {new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(product.price)}
                  </span>
                </p>
                <button className="mt-4 w-full bg-blue-500 text-white py-2 rounded hover:bg-blue-600 transition">
                  Xem chi tiết
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default HomePage;