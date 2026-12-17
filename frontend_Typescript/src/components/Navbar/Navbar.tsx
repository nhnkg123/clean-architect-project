import { NavLink } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";

const Navbar = () => {
  const { user, logout } = useAuth();
  const isLoggedIn = !!user;

  return (
    <nav className="bg-slate-800 text-white px-8 py-4">
      <div className="flex justify-between items-center">
        <div className="flex gap-6">
          <NavLink to="/app">Home</NavLink>
          <NavLink to="/app/about">About</NavLink>
          <NavLink to="/app/contact">Contact</NavLink>
        </div>

        {isLoggedIn ? (
          <div className="flex gap-4 justify-between items-center">
            <span>Hi, {user?.email} 👋</span>
            <button
              onClick={logout}
              className="bg-gray-600 text-white px-4 py-2 rounded"
            >
              Logout
            </button>
          </div>
        ) : (
          <NavLink to="/" className="bg-blue-600 px-4 py-2 rounded">
            Login
          </NavLink>
        )}
      </div>
    </nav>
  );
};

export default Navbar;
