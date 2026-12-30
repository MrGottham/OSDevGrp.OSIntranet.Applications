import ServiceBase from './ServiceBase';

export default class ContactService extends ServiceBase {
    async getContacts(filter) {
        const query = filter === undefined || filter === null ? '' : `?filter=${encodeURIComponent(filter)}`;
        const response = await fetch(this.resolveEndpoint(`/api/contact${query}`), { credentials: 'include' });
        if (response.ok) {
            return await response.json();
        }

        throw await this.generateError(response);
    }
}