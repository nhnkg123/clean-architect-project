import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { loginSchema } from "../../schemas/login.schema";
import type { LoginForm } from "../../schemas/login.schema";

import { login } from "../../api/auth.api";

import { useAuth } from "../../context/AuthContext";

import { useNavigate } from "react-router-dom";

const LoginPage = () => {
  const navigate = useNavigate();
  const auth = useAuth();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
  });

  const onSubmit = async (data: LoginForm) => {
    console.log(data);
    try {
      const response = await login(data);
      auth.login(response);
      navigate("/app");
    } catch {
      alert("Invalid username or password");
    }
  };

  return (
    <div className="flex justify-center items-center h-screen bg-gray-100">
      <form
        onSubmit={handleSubmit(onSubmit)}
        className="bg-white rounded-lg shadow-lg p-8 w-96 space-y-4"
      >
        <h1 className="text-2xl font-bold">Login</h1>

        <div>
          <input
            {...register("username")}
            placeholder="Username"
            className="border w-full p-2 rounded"
          />

          <p className="text-red-500">{errors.username?.message}</p>
        </div>

        <div>
          <input
            type="password"
            {...register("password")}
            placeholder="Password"
            className="border w-full p-2 rounded"
          />

          <p className="text-red-500">{errors.password?.message}</p>
        </div>

        <button className="bg-blue-600 text-white w-full rounded p-2">
          Login
        </button>
      </form>
    </div>
  );
};

export default LoginPage;
