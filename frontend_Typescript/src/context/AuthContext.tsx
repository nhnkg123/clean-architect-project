import { createContext, useContext, useState } from "react";
import type { LoginResponse, UserDto } from "../types/authType";

// interface AuthContextType {
//   token: string | null;
//   login(token: string): void;
//   logout(): void;
// }

interface AuthContextType {
  token: string | null;

  user: UserDto | null;

  isAuthenticated: boolean;

  loading: boolean;

  login(response: LoginResponse): void;

  logout(): void;
}

const AuthContext = createContext<AuthContextType>(null!);

export const AuthProvider = ({ children }: React.PropsWithChildren) => {
  const [token, setToken] = useState<string | null>(() => {
    const storedToken = localStorage.getItem("token");
    return storedToken ? storedToken : null;
  });
  const [user, setUser] = useState<UserDto | null>(() => {
    const storedUser = localStorage.getItem("user");
    return storedUser ? JSON.parse(storedUser) : null;
  });
  const [loading, setLoading] = useState<boolean>(false);

  const login = (response: LoginResponse) => {
    console.log("Login response................:", response);
    localStorage.setItem("token", response.token);
    localStorage.setItem("user", JSON.stringify(response.user));
    setToken(response.token);
    setUser(response.user);
  };

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        isAuthenticated: !!token,
        loading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
