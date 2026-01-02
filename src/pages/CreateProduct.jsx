import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import productApi from '../api/productApi';

const CreateProduct = () => {
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    productName: '',
    price: '',
    categoryId: 1 // Mặc định chọn danh mục 1 (Bạn có thể làm API lấy danh sách Category để chọn)
  });

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await productApi.create({
        ...formData,
        price: parseFloat(formData.price),
        categoryId: parseInt(formData.categoryId)
      });
      alert('Thêm thành công!');
      navigate('/'); // Quay về trang chủ
    } catch (error) {
      alert('Lỗi: ' + error.message);
    }
  };

  return (
    <div className="max-w-md mx-auto mt-10 bg-white p-8 rounded-xl shadow-md">
      <h2 className="text-2xl font-bold mb-6 text-center text-gray-800">Thêm Sản Phẩm Mới</h2>
      <form onSubmit={handleSubmit}>
        <div className="mb-4">
          <label className="block text-gray-700 text-sm font-bold mb-2">Tên sản phẩm</label>
          <input 
            type="text" 
            name="productName"
            className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Nhập tên sản phẩm..."
            onChange={handleChange}
            required
          />
        </div>

        <div className="mb-4">
          <label className="block text-gray-700 text-sm font-bold mb-2">Giá (VNĐ)</label>
          <input 
            type="number" 
            name="price"
            className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Ví dụ: 50000"
            onChange={handleChange}
            required
          />
        </div>

        <div className="mb-6">
          <label className="block text-gray-700 text-sm font-bold mb-2">Mã Danh mục (ID)</label>
          <input 
            type="number" 
            name="categoryId"
            className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            value={formData.categoryId}
            onChange={handleChange}
          />
          <p className="text-xs text-gray-500 mt-1">*Tạm thời nhập ID số (1, 2...)</p>
        </div>

        <button 
          type="submit" 
          className="w-full bg-green-500 text-white font-bold py-3 rounded-lg hover:bg-green-600 transition"
        >
          Lưu Sản Phẩm
        </button>
      </form>
    </div>
  );
};

export default CreateProduct;