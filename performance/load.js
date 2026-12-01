import http from 'k6/http';
import { check, sleep } from 'k6';

const mode = __ENV.QARYATI_PERF_MODE || 'read';
const phase = __ENV.QARYATI_PERF_PHASE || 'baseline';

const baseUrl = 'http://api:8080';

const dataset = JSON.parse(__ENV.QARYATI_PERF_DATA);

const headers = {
    'Content-Type': 'application/json',
    Authorization: `Bearer ${__ENV.QARYATI_PERF_TOKEN}`
};

let currentVersion = null;

export const options = {
    vus: mode === 'read' ? 20 : 5,
    duration: '30s',

    summaryTrendStats: [
        'avg',
        'min',
        'med',
        'max',
        'p(90)',
        'p(95)'
    ],

    thresholds: {
        http_req_failed: ['rate<0.01'],
        checks: ['rate>0.99']
    }
};

export default function () {
    if (mode === 'read') {
        readScenario();
    } else {
        writeScenario();
    }
}

function readScenario() {
    const page = (__ITER % 10) + 1;

    const url =
        `${baseUrl}/api/v1/villages` +
        `?governorateId=${dataset.governorateId}` +
        `&search=QaryatiPerfRead` +
        `&page=${page}&pageSize=20&sortBy=name`;

    const response = http.get(url, {
        tags: { name: 'Village Search' }
    });

    check(response, {
        'search returns 200': r => r.status === 200,

        'search returns expected page': r =>
            r.status === 200 &&
            r.json('items').length === 20
    });

    sleep(0.1);
}

function writeScenario() {
    const village = dataset.writeVillages[__VU - 1];

    if (currentVersion === null) {
        currentVersion = village.version;
    }

    const payload = JSON.stringify({
        nameAr: village.nameAr,
        nameEn: village.nameEn,
        governorateId: dataset.governorateId,
        municipality: 'Benchmark',
        latitude: 32.221,
        longitude: 35.254,

        locationDescription:
            `Synthetic benchmark update ${__VU}-${__ITER}`,

        version: currentVersion
    });

    const response = http.put(
        `${baseUrl}/api/v1/villages/${village.id}`,
        payload,
        {
            headers,
            tags: { name: 'Authenticated Village Update' }
        }
    );

    check(response, {
        'update returns 200': r => r.status === 200,

        'update returns version': r =>
            r.status === 200 &&
            !!r.json('version')
    });

    if (response.status === 200) {
        currentVersion = response.json('version');
    }

    sleep(0.2);
}

export function handleSummary(data) {
    const duration = data.metrics.http_req_duration.values;
    const requests = data.metrics.http_reqs.values;
    const errors = data.metrics.http_req_failed.values;

    const report = {
        phase,
        scenario: mode,
        virtualUsers: mode === 'read' ? 20 : 5,
        duration: '30s',
        k6Version: '1.0.0',

        averageResponseTimeMs: duration.avg,
        p95ResponseTimeMs: duration['p(95)'],

        minimumResponseTimeMs: duration.min,
        maximumResponseTimeMs: duration.max,

        totalRequests: requests.count,
        throughputRequestsPerSecond: requests.rate,

        errorRatePercent: errors.rate * 100,
        failedRequests: errors.passes,

        checkSuccessPercent:
            data.metrics.checks.values.rate * 100
    };

    const output = JSON.stringify(report, null, 2);

    return {
        stdout: output + '\n',

        [`/work/results/${phase}-${mode}.json`]:
            output + '\n'
    };
}
