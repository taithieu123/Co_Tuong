import React, { useRef, useState } from 'react';
import { Eye, EyeOff } from 'lucide-react';

interface AuthViewProps {
  defaultEmail: string;
  onAuthenticated: (name: string, email: string) => void;
}

export const AuthView: React.FC<AuthViewProps> = ({ defaultEmail, onAuthenticated }) => {
  const [panel, setPanel] = useState<'login' | 'register' | 'forgot'>('login');

  const [loginEmail, setLoginEmail] = useState(defaultEmail);
  const [loginPw, setLoginPw] = useState('kydai2026');
  const [showPw, setShowPw] = useState(false);

  const [regName, setRegName] = useState('');
  const [regEmail, setRegEmail] = useState('');
  const [regPw, setRegPw] = useState('');
  const [showOtp, setShowOtp] = useState(false);
  const [otp, setOtp] = useState(['4', '8', '2', '9', '1', '6']);
  const otpRefs = useRef<(HTMLInputElement | null)[]>([]);

  const [forgotEmail, setForgotEmail] = useState('');
  const [resetSent, setResetSent] = useState(false);

  const handleLogin = (e: React.FormEvent) => {
    e.preventDefault();
    const displayName = loginEmail.includes('@')
      ? loginEmail.split('@')[0].replace(/[._-]/g, ' ').replace(/\b\w/g, (c) => c.toUpperCase())
      : loginEmail.trim() || 'Minh Khôi';
    onAuthenticated(
      loginEmail === defaultEmail ? 'Minh Khôi' : displayName,
      loginEmail.trim() || defaultEmail
    );
  };

  const handleRegister = (e: React.FormEvent) => {
    e.preventDefault();
    setShowOtp(true);
  };

  const handleOtpChange = (index: number, value: string) => {
    const digit = value.replace(/\D/g, '').slice(-1);
    const next = [...otp];
    next[index] = digit;
    setOtp(next);
    if (digit && index < 5) {
      otpRefs.current[index + 1]?.focus();
    }
  };

  return (
    <main className="min-h-screen bg-light-surface text-light-on-surface flex flex-col items-center justify-center p-6">
      <div className="w-full max-w-md flex flex-col gap-6">
        {/* Brand Header */}
        <header className="flex flex-col items-center text-center gap-3">
          <div className="w-12 h-12 rounded-full bg-light-primary text-light-on-primary flex items-center justify-center font-piece text-[24px] font-bold">
            將
          </div>
          <div className="flex flex-col gap-1">
            <h1 className="font-headline text-[28px] leading-[34px] font-bold tracking-tight text-light-on-surface">
              Kỳ Đài Cờ Tướng
            </h1>
            <p className="text-[14px] text-light-on-surface-variant">
              Đăng nhập hoặc tạo tài khoản để thi đấu xếp hạng Elo
            </p>
          </div>
        </header>

        {/* Auth Card */}
        <section className="rounded-md bg-light-surface-container-lowest border border-light-outline-variant overflow-hidden">
          <div role="tablist" className="grid grid-cols-2 border-b border-light-outline-variant bg-light-surface-container-low">
            <button
              role="tab"
              aria-selected={panel === 'login' || panel === 'forgot'}
              type="button"
              onClick={() => {
                setPanel('login');
                setResetSent(false);
              }}
              className={`px-4 py-3 text-[14px] font-semibold transition-colors cursor-pointer ${
                panel === 'login' || panel === 'forgot'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Đăng nhập
            </button>
            <button
              role="tab"
              aria-selected={panel === 'register'}
              type="button"
              onClick={() => setPanel('register')}
              className={`px-4 py-3 text-[14px] font-semibold transition-colors cursor-pointer ${
                panel === 'register'
                  ? 'text-light-primary border-b-2 border-light-primary bg-light-surface-container-lowest'
                  : 'text-light-on-surface-variant hover:text-light-on-surface'
              }`}
            >
              Đăng ký tài khoản
            </button>
          </div>

          {panel === 'login' && (
            <div role="tabpanel" className="p-6 flex flex-col gap-4">
              <form onSubmit={handleLogin} className="flex flex-col gap-4">
                <label className="flex flex-col gap-1.5">
                  <span className="text-[12px] font-semibold text-light-on-surface">
                    Email hoặc tên đăng nhập
                  </span>
                  <input
                    type="text"
                    required
                    value={loginEmail}
                    onChange={(e) => setLoginEmail(e.target.value)}
                    className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                  />
                </label>

                <label className="flex flex-col gap-1.5">
                  <div className="flex items-center justify-between">
                    <span className="text-[12px] font-semibold text-light-on-surface">Mật khẩu</span>
                    <button
                      type="button"
                      onClick={() => setPanel('forgot')}
                      className="text-[12px] font-medium text-light-primary hover:underline cursor-pointer"
                    >
                      Quên mật khẩu?
                    </button>
                  </div>
                  <div className="relative flex items-center">
                    <input
                      type={showPw ? 'text' : 'password'}
                      required
                      value={loginPw}
                      onChange={(e) => setLoginPw(e.target.value)}
                      className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant pl-3 pr-10 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                    />
                    <button
                      type="button"
                      aria-label={showPw ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                      onClick={() => setShowPw((v) => !v)}
                      className="absolute right-2.5 text-light-on-surface-variant hover:text-light-on-surface cursor-pointer"
                    >
                      {showPw ? <EyeOff className="w-[18px] h-[18px]" /> : <Eye className="w-[18px] h-[18px]" />}
                    </button>
                  </div>
                </label>

                <button
                  type="submit"
                  className="w-full inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                >
                  Đăng nhập vào sảnh
                </button>
              </form>
            </div>
          )}

          {panel === 'register' && (
            <div role="tabpanel" className="p-6 flex flex-col gap-4">
              <form onSubmit={handleRegister} className="flex flex-col gap-4">
                <label className="flex flex-col gap-1.5">
                  <span className="text-[12px] font-semibold text-light-on-surface">
                    Tên kỳ thủ hiển thị
                  </span>
                  <input
                    type="text"
                    required
                    value={regName}
                    onChange={(e) => setRegName(e.target.value)}
                    placeholder="Ví dụ: Trần Quốc Bảo"
                    className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                  />
                </label>

                <label className="flex flex-col gap-1.5">
                  <span className="text-[12px] font-semibold text-light-on-surface">
                    Email nhận mã OTP
                  </span>
                  <input
                    type="email"
                    required
                    value={regEmail}
                    onChange={(e) => setRegEmail(e.target.value)}
                    placeholder="ban@example.com"
                    className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                  />
                </label>

                <label className="flex flex-col gap-1.5">
                  <span className="text-[12px] font-semibold text-light-on-surface">Mật khẩu</span>
                  <input
                    type="password"
                    required
                    minLength={8}
                    value={regPw}
                    onChange={(e) => setRegPw(e.target.value)}
                    placeholder="Tối thiểu 8 ký tự"
                    className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                  />
                </label>

                <button
                  type="submit"
                  className="w-full inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                >
                  Gửi mã xác thực OTP
                </button>
              </form>

              {showOtp && (
                <div className="flex flex-col gap-4 pt-4 border-t border-light-outline-variant">
                  <div className="flex flex-col gap-1">
                    <span className="text-[12px] font-semibold text-light-on-surface">
                      Nhập mã OTP 6 chữ số
                    </span>
                    <span className="text-[12px] text-light-on-surface-variant">
                      Tài khoản chưa kích hoạt sẽ tự xóa sau 24 giờ.
                    </span>
                  </div>
                  <div className="grid grid-cols-6 gap-2">
                    {otp.map((digit, i) => (
                      <input
                        key={i}
                        ref={(el) => {
                          otpRefs.current[i] = el;
                        }}
                        type="text"
                        inputMode="numeric"
                        maxLength={1}
                        value={digit}
                        aria-label={`Số OTP ${i + 1}`}
                        onChange={(e) => handleOtpChange(i, e.target.value)}
                        className="text-center font-mono text-[22px] font-semibold rounded bg-light-surface-container-lowest border border-light-outline-variant py-2 text-light-on-surface focus:border-light-primary focus:outline-none"
                      />
                    ))}
                  </div>
                  <button
                    type="button"
                    onClick={() => onAuthenticated(regName.trim() || 'Kỳ thủ mới', regEmail.trim() || defaultEmail)}
                    className="w-full inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded bg-light-primary text-light-on-primary text-[14px] font-semibold hover:bg-light-primary-container transition-colors cursor-pointer"
                  >
                    Xác thực &amp; Kích hoạt
                  </button>
                </div>
              )}
            </div>
          )}

          {panel === 'forgot' && (
            <div role="tabpanel" className="p-6 flex flex-col gap-4">
              <div className="flex flex-col gap-1">
                <h2 className="font-title text-[16px] font-semibold text-light-on-surface">
                  Khôi phục mật khẩu
                </h2>
                <p className="text-[12px] text-light-on-surface-variant">
                  Nhập email đã đăng ký để nhận liên kết đặt lại mật khẩu.
                </p>
              </div>
              <label className="flex flex-col gap-1.5">
                <span className="text-[12px] font-semibold text-light-on-surface">Email tài khoản</span>
                <input
                  type="email"
                  value={forgotEmail}
                  onChange={(e) => setForgotEmail(e.target.value)}
                  placeholder="minhkhoi@kydai.vn"
                  className="w-full rounded bg-light-surface-container-lowest border border-light-outline-variant px-3 py-2 text-[14px] text-light-on-surface focus:border-light-primary focus:outline-none focus:ring-1 focus:ring-light-primary"
                />
              </label>
              <div className="flex items-center justify-between gap-2">
                <button
                  type="button"
                  onClick={() => setPanel('login')}
                  className="px-4 py-2 rounded bg-light-surface-container text-light-on-surface text-[12px] font-semibold hover:bg-light-surface-container-high cursor-pointer"
                >
                  Quay lại
                </button>
                <button
                  type="button"
                  onClick={() => setResetSent(true)}
                  className="px-4 py-2 rounded bg-light-primary text-light-on-primary text-[12px] font-semibold hover:bg-light-primary-container cursor-pointer"
                >
                  Gửi liên kết khôi phục
                </button>
              </div>
              {resetSent && (
                <p className="text-[12px] font-medium text-success">
                  Đã gửi hướng dẫn đặt lại mật khẩu tới email của bạn.
                </p>
              )}
            </div>
          )}
        </section>
      </div>
    </main>
  );
};
