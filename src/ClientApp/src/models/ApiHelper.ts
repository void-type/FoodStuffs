import type { ApiConfig, QueryParamsType } from '../api/http-client';
import { Api } from '../api/Api';

const defaultHeaders: Record<string, string> = {};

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
      return new AppApi(apiConfig);
    }

    return new AppApi({
      baseApiParams: {
        headers: defaultHeaders,
      },
    });
  }

  static imageUrl(fileName: number | string) {
    return `/api/images/${fileName}`;
  }
}
