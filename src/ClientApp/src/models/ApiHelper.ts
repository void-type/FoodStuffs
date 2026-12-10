import type { ApiConfig, QueryParamsType } from '../api/http-client';
import { Api } from '../api/Api';

const defaultHeaders: Record<string, string> = {};

// A 401 means the session ended, for example because the user was removed. Signing in again returns to the same page.
const fetchWithSignIn: typeof fetch = async (...parameters) => {
  const response = await fetch(...parameters);

  if (response.status === 401) {
    const returnUrl = `${window.location.pathname}${window.location.search}`;
    window.location.assign(`/auth/login?returnUrl=${encodeURIComponent(returnUrl)}`);

    // Stay pending while the browser navigates so the caller doesn't show an error first.
    return new Promise<Response>(() => {});
  }

  return response;
};

// The generated client only drops undefined query values and sends null as the text "null", which a nullable bool or int
// parameter can't bind (a 400 problem details response under [ApiController]). Treat null as "not set" instead.
class AppApi extends Api {
  protected override toQueryString(rawQuery?: QueryParamsType): string {
    const query = Object.fromEntries(
      Object.entries(rawQuery ?? {}).filter(([, value]) => value !== null),
    );

    return super.toQueryString(query);
  }
}

export default class ApiHelper {
  static setHeader(headerName: string, headerValue: string) {
    defaultHeaders[headerName] = headerValue;
  }

  static client(apiConfig?: ApiConfig<unknown>) {
    if (apiConfig) {
      return new AppApi({ customFetch: fetchWithSignIn, ...apiConfig });
    }

    return new AppApi({
      baseApiParams: {
        headers: defaultHeaders,
      },
      customFetch: fetchWithSignIn,
    });
  }

  // Not part of the generated client because it isn't under /api. Returns false when the server didn't end the session, so the
  // caller doesn't tell the person they're signed out while the cookie still works.
  static async signOut(): Promise<boolean> {
    try {
      const response = await fetch('/auth/logout', {
        method: 'POST',
        headers: defaultHeaders,
        credentials: 'same-origin',
      });

      if (!response.ok) {
        return false;
      }
    } catch {
      return false;
    }

    window.location.assign('/auth/signed-out');
    return true;
  }

  static imageUrl(fileName: number | string) {
    return `/api/images/${fileName}`;
  }
}
