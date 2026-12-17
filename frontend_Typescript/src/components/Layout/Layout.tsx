import { Outlet } from "react-router-dom";
import Navbar from "../Navbar/Navbar";

const Layout = () => {
  return (
    <>
      <Navbar />

      <main className="container mx-auto mt-10">
        <Outlet />
      </main>
    </>
  );
};

export default Layout;
