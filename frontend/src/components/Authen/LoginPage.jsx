import { useState } from 'react';
import './LoginPage.css';

export default function LoginPage() {
	const [username, setUsername] = useState('');
	const [password, setPassword] = useState('');

	const handleSubmit = (e) => {
		e.preventDefault();
		console.log('Login attempt', { username, password });
		alert(`Logging in as ${username}`);
	};

	return (
		<div className="login-page">
			<div className="login-card">
				<h1 className="login-title">Sign in to your account</h1>
				<form className="login-form" onSubmit={handleSubmit}>
					<div className="form-group">
						<label htmlFor="username" className="form-label">Username</label>
						<input
							id="username"
							className="form-input"
							type="text"
							value={username}
							onChange={(e) => setUsername(e.target.value)}
							placeholder="Enter username"
							required
						/>
					</div>
					<div className="form-group">
						<label htmlFor="password" className="form-label">Password</label>
						<input
							id="password"
							className="form-input"
							type="password"
							value={password}
							onChange={(e) => setPassword(e.target.value)}
							placeholder="Enter password"
							required
						/>
					</div>
					<button type="submit" className="login-button">Login</button>
				</form>
			</div>
		</div>
	);
}

