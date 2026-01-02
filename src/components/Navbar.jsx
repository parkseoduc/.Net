import { Link } from 'react-router-dom';

const Navbar = () => {
  return (
    <nav className="bg-blue-600 shadow-lg">
      <div className="max-w-6xl mx-auto px-4">
        <div className="flex justify-between items-center py-4">
          <Link to="/" className="text-white text-2xl font-bold hover:text-gray-200">
            Product Store 🛒
          </Link>
          <div className="flex space-x-4">
            <Link to="/" className="text-white hover:bg-blue-700 px-3 py-2 rounded">
              Danh sách SP
            </Link>
            <Link to="/create" className="bg-white text-blue-600 hover:bg-gray-100 px-4 py-2 rounded font-bold">
              + Thêm mới
            </Link>
          </div>
        </div>
      </div>
    </nav>
  );
};

export default Navbar;